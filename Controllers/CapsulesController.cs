using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TimeCapsule.API.Models.Entities;
using TimeCapsule.API.Repositories;
using TimeCapsule.API.Services;
using TimeCapsule.Models.DTOs.Capsules;

namespace TimeCapsule.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]  // Autoryzacja WŁĄCZONA
    public class CapsulesController : ControllerBase
    {
        private readonly ITimeCapsuleRepository _capsuleRepository;
        private readonly IEncryptionService _encryptionService;
        private readonly ILogger<CapsulesController> _logger;

        public CapsulesController(
            ITimeCapsuleRepository capsuleRepository,
            IEncryptionService encryptionService,
            ILogger<CapsulesController> logger)
        {
            _capsuleRepository = capsuleRepository;
            _encryptionService = encryptionService;
            _logger = logger;
        }

        // Metoda pomocnicza do pobierania UserId z różnych claimów
        private string GetUserId()
        {
            // Sprawdź różne możliwe claimy w zależności od providera
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value  // Standard .NET
                      ?? User.FindFirst("sub")?.Value                      // Standard JWT
                      ?? User.FindFirst("oid")?.Value                      // Azure AD Object ID
                      ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                      ?? User.FindFirst(ClaimTypes.Email)?.Value           // Email jako fallback
                      ?? "unknown-user";                                   // Ostateczny fallback

            _logger.LogDebug("Pobrano UserId: {UserId} z claimów", userId);
            return userId;
        }

        // Metoda pomocnicza do pobierania DisplayName
        private string GetDisplayName()
        {
            var displayName = User.FindFirst("name")?.Value                     // Standard JWT
                           ?? User.FindFirst(ClaimTypes.Name)?.Value            // Standard .NET
                           ?? User.FindFirst("preferred_username")?.Value       // Azure AD
                           ?? User.FindFirst(ClaimTypes.GivenName)?.Value       // Imię
                           ?? User.Identity?.Name                               // Identity name
                           ?? User.FindFirst(ClaimTypes.Email)?.Value           // Email jako fallback
                           ?? "Użytkownik";                                     // Ostateczny fallback

            _logger.LogDebug("Pobrano DisplayName: {DisplayName}", displayName);
            return displayName;
        }

        // POST /api/Capsules - Tworzenie nowej kapsuły
        [HttpPost]
        public async Task<ActionResult<CapsuleResponse>> CreateCapsule([FromBody] CreateCapsuleRequest request)
        {
            try
            {
                // Pobierz userId i displayName z tokenu
                var userId = GetUserId();
                var displayName = GetDisplayName();

                _logger.LogInformation("Tworzenie kapsuły przez użytkownika: {UserId} ({DisplayName})", userId, displayName);

                // Walidacja - jeśli userId to fallback, możesz rzucić błąd
                if (userId == "unknown-user")
                {
                    _logger.LogWarning("Nie znaleziono UserId w tokenie");
                    return Unauthorized("Nieprawidłowy token - brak identyfikatora użytkownika");
                }

                // Walidacja daty odblokowania
                var minDate = DateTime.UtcNow.AddMinutes(1); //AddHours(24);
                var maxDate = DateTime.UtcNow.AddYears(50);

                if (request.UnlockDate < minDate)
                {
                    return BadRequest("Data odblokowania musi być co najmniej 24 godziny w przyszłości");
                }

                if (request.UnlockDate > maxDate)
                {
                    return BadRequest("Data odblokowania nie może być dalej niż 50 lat w przyszłości");
                }

                // Walidacja poziomu dostępu
                var validAccessLevels = new[] { "Private", "Friends", "Public" };
                if (!validAccessLevels.Contains(request.AccessLevel))
                {
                    return BadRequest("Nieprawidłowy poziom dostępu. Dopuszczalne wartości: Private, Friends, Public");
                }

                // Przygotuj encję kapsuły
                var capsule = new TimeCapsuleEntity
                {
                    PartitionKey = userId,
                    RowKey = Guid.NewGuid().ToString(),
                    Title = request.Title,
                    Description = request.Description,
                    UnlockDate = request.UnlockDate.ToUniversalTime(),
                    AccessLevel = request.AccessLevel,
                    CreatedDate = DateTime.UtcNow,
                    IsUnlocked = false,
                    ViewCount = 0,
                    AuthorId = userId,
                    AuthorDisplayName = displayName  // Pobrane z tokenu!
                };

                _logger.LogInformation("Kapsuła utworzona: {Title}, odblokowanie: {UnlockDate}, Autor: {Author}",
                    request.Title, request.UnlockDate, displayName);

                // Szyfruj treść
                if (!string.IsNullOrWhiteSpace(request.Content))
                {
                    capsule.EncryptedContent = _encryptionService.Encrypt(request.Content);
                    _logger.LogDebug("Treść kapsuły zaszyfrowana");
                }

                // Zapisz do bazy
                var createdCapsule = await _capsuleRepository.CreateAsync(capsule);
                _logger.LogInformation("Kapsuła zapisana do bazy: {CapsuleId}", createdCapsule.RowKey);

                // Zwróć odpowiedź
                var response = new CapsuleResponse
                {
                    Id = createdCapsule.RowKey,
                    Title = createdCapsule.Title,
                    Description = createdCapsule.Description,
                    Content = null,
                    UnlockDate = createdCapsule.UnlockDate,
                    CreatedDate = createdCapsule.CreatedDate,
                    IsUnlocked = createdCapsule.IsUnlocked,
                    AccessLevel = createdCapsule.AccessLevel,
                    DaysUntilUnlock = Math.Max(0, (int)(createdCapsule.UnlockDate - DateTime.UtcNow).TotalDays),
                    CanViewContent = false,
                    AuthorId = createdCapsule.AuthorId,
                    AuthorDisplayName = createdCapsule.AuthorDisplayName,  // Będzie prawidłowe!
                    ViewCount = 0
                };

                _logger.LogInformation("Kapsuła utworzona pomyślnie: {CapsuleId} przez {Author}",
                    response.Id, displayName);
                return CreatedAtAction(nameof(GetCapsule), new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas tworzenia kapsuły");
                return StatusCode(500, "Wystąpił błąd podczas tworzenia kapsuły");
            }
        }

        // GET /api/Capsules/{id} - Pobieranie kapsuły po ID
        [HttpGet("{id}")]
        public async Task<ActionResult<CapsuleResponse>> GetCapsule(string id)
        {
            try
            {
                var userId = GetUserId();

                _logger.LogInformation("Pobieranie kapsuły {CapsuleId} przez użytkownika {UserId}", id, userId);

                var capsule = await _capsuleRepository.GetByIdAsync(userId, id);

                if (capsule == null)
                {
                    _logger.LogWarning("Kapsuła {CapsuleId} nie znaleziona dla użytkownika {UserId}", id, userId);
                    return NotFound("Kapsuła nie została znaleziona");
                }

                _logger.LogInformation("Kapsuła znaleziona: {Title} (Autor: {Author})",
                    capsule.Title, capsule.AuthorDisplayName);

                var canViewContent = capsule.IsUnlocked || DateTime.UtcNow >= capsule.UnlockDate;
                string decryptedContent = null;

                if (canViewContent && !string.IsNullOrEmpty(capsule.EncryptedContent))
                {
                    try
                    {
                        _logger.LogDebug("Odszyfrowywanie kapsuły {CapsuleId}", id);
                        decryptedContent = _encryptionService.Decrypt(capsule.EncryptedContent);

                        if (!capsule.IsUnlocked)
                        {
                            capsule.IsUnlocked = true;
                            _logger.LogInformation("Kapsuła {CapsuleId} odblokowana", id);
                        }
                        capsule.ViewCount++;
                        await _capsuleRepository.UpdateAsync(capsule);
                        _logger.LogDebug("Licznik odsłon zaktualizowany: {ViewCount}", capsule.ViewCount);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Błąd podczas odszyfrowywania kapsuły {CapsuleId}", id);
                        decryptedContent = "[Błąd podczas odszyfrowywania treści]";
                    }
                }

                var response = new CapsuleResponse
                {
                    Id = capsule.RowKey,
                    Title = capsule.Title,
                    Description = capsule.Description,
                    Content = decryptedContent,
                    UnlockDate = capsule.UnlockDate,
                    CreatedDate = capsule.CreatedDate,
                    IsUnlocked = capsule.IsUnlocked,
                    AccessLevel = capsule.AccessLevel,
                    DaysUntilUnlock = Math.Max(0, (int)(capsule.UnlockDate - DateTime.UtcNow).TotalDays),
                    CanViewContent = canViewContent,
                    AuthorId = capsule.AuthorId,
                    AuthorDisplayName = capsule.AuthorDisplayName,
                    ViewCount = capsule.ViewCount
                };

                _logger.LogInformation("Kapsuła {CapsuleId} zwrócona pomyślnie", id);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania kapsuły {CapsuleId}", id);
                return StatusCode(500, "Wystąpił błąd podczas pobierania kapsuły");
            }
        }

        // DELETE /api/Capsules/{id} - Usuwanie kapsuły
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCapsule(string id)
        {
            try
            {
                var userId = GetUserId();

                _logger.LogInformation("Usuwanie kapsuły {CapsuleId} przez użytkownika {UserId}", id, userId);

                if (!await _capsuleRepository.ExistsAsync(userId, id))
                {
                    _logger.LogWarning("Kapsuła {CapsuleId} nie znaleziona do usunięcia", id);
                    return NotFound("Kapsuła nie została znaleziona");
                }

                await _capsuleRepository.DeleteAsync(userId, id);
                _logger.LogInformation("Kapsuła {CapsuleId} usunięta pomyślnie", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas usuwania kapsuły {CapsuleId}", id);
                return StatusCode(500, "Wystąpił błąd podczas usuwania kapsuły");
            }
        }

        // GET /api/Capsules/my - Pobieranie wszystkich kapsuł użytkownika
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<CapsuleResponse>>> GetMyCapsules()
        {
            try
            {
                var userId = GetUserId();

                _logger.LogInformation("Pobieranie wszystkich kapsuł użytkownika {UserId}", userId);

                var capsules = await _capsuleRepository.GetAllByUserAsync(userId);
                _logger.LogInformation("Znaleziono {Count} kapsuł użytkownika {UserId}", capsules.Count(), userId);

                var responses = capsules.Select(capsule => new CapsuleResponse
                {
                    Id = capsule.RowKey,
                    Title = capsule.Title,
                    Description = capsule.Description,
                    Content = null,
                    UnlockDate = capsule.UnlockDate,
                    CreatedDate = capsule.CreatedDate,
                    IsUnlocked = capsule.IsUnlocked,
                    AccessLevel = capsule.AccessLevel,
                    DaysUntilUnlock = Math.Max(0, (int)(capsule.UnlockDate - DateTime.UtcNow).TotalDays),
                    CanViewContent = capsule.IsUnlocked || DateTime.UtcNow >= capsule.UnlockDate,
                    AuthorId = capsule.AuthorId,
                    AuthorDisplayName = capsule.AuthorDisplayName,
                    ViewCount = capsule.ViewCount
                }).ToList();

                _logger.LogInformation("Zwrócono {Count} kapsuł użytkownika {UserId}", responses.Count, userId);
                return Ok(responses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Błąd podczas pobierania kapsuł użytkownika");
                return StatusCode(500, "Wystąpił błąd podczas pobierania kapsuł");
            }
        }
    }
}
