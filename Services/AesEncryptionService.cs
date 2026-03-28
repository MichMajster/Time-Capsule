using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace TimeCapsule.API.Services
{
    public class AesEncryptionService : IEncryptionService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;
        private readonly IConfiguration _configuration;

        public AesEncryptionService(IConfiguration configuration)
        {
            _configuration = configuration;

            Console.WriteLine("Initializing AesEncryptionService...");

            // Inicjalizuj klucze
            byte[] key, iv;

            // Tryb 1: Spróbuj użyć Azure Key Vault
            var keyVaultUrl = _configuration["KeyVault:VaultUri"];

            if (!string.IsNullOrEmpty(keyVaultUrl) && !keyVaultUrl.Contains("localhost"))
            {
                try
                {
                    Console.WriteLine($"Attempting to connect to Key Vault: {keyVaultUrl}");

                    var credential = new DefaultAzureCredential();
                    var secretClient = new SecretClient(new Uri(keyVaultUrl), credential);

                    // Pobierz klucze z Key Vault
                    Console.WriteLine("Fetching EncryptionKey from Key Vault...");
                    var keySecret = secretClient.GetSecret("EncryptionKey");

                    Console.WriteLine("Fetching EncryptionIV from Key Vault...");
                    var ivSecret = secretClient.GetSecret("EncryptionIV");

                    key = Encoding.UTF8.GetBytes(keySecret.Value.Value.PadRight(32, '!').Substring(0, 32));
                    iv = Encoding.UTF8.GetBytes(ivSecret.Value.Value.PadRight(16, '!').Substring(0, 16));

                    Console.WriteLine("Successfully loaded encryption keys from Azure Key Vault");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Key Vault error: {ex.Message}");
                    Console.WriteLine("Falling back to local configuration...");
                    UseLocalKeys(out key, out iv);
                }
            }
            else
            {
                // Tryb 2: Użyj lokalnych kluczy (development)
                Console.WriteLine("Using local encryption keys (development mode)");
                UseLocalKeys(out key, out iv);
            }

            // Przypisz do pól readonly TYLKO RAZ w konstruktorze
            _key = key;
            _iv = iv;

            // Sprawdź długości kluczy
            Console.WriteLine($"Key length: {_key.Length} bytes (expected: 32)");
            Console.WriteLine($"IV length: {_iv.Length} bytes (expected: 16)");
        }

        private void UseLocalKeys(out byte[] key, out byte[] iv)
        {
            // Pobierz z appsettings.json lub użyj domyślnych
            var keyString = _configuration["Encryption:Key"]
                ?? "bG$8#kP3@mZ9!xV2&qR5^tN1*yW6%cF4(";
            var ivString = _configuration["Encryption:IV"]
                ?? "1n!t!@lV3ct0rA3S!";

            // Upewnij się, że klucze mają odpowiednią długość
            key = Encoding.UTF8.GetBytes(keyString.PadRight(32, '!').Substring(0, 32));
            iv = Encoding.UTF8.GetBytes(ivString.PadRight(16, '!').Substring(0, 16));

            Console.WriteLine("WARNING: Using LOCAL encryption keys - suitable for DEVELOPMENT only!");
            Console.WriteLine($"Key: {keyString.Substring(0, 5)}... (truncated)");
            Console.WriteLine($"IV: {ivString}");
        }

        public string GenerateCapsuleKey()
        {
            // Generuj losowy klucz dla kapsuły
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
            var random = new Random();

            return new string(Enumerable.Repeat(chars, 32)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            try
            {
                using var aes = Aes.Create();
                aes.Key = _key;
                aes.IV = _iv;

                var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using var ms = new MemoryStream();
                using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
                using var sw = new StreamWriter(cs);

                sw.Write(plainText);
                sw.Flush();
                cs.FlushFinalBlock();

                return Convert.ToBase64String(ms.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encryption error: {ex.Message}");
                throw;
            }
        }

        public string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            try
            {
                using var aes = Aes.Create();
                aes.Key = _key;
                aes.IV = _iv;

                var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                var cipherBytes = Convert.FromBase64String(cipherText);

                using var ms = new MemoryStream(cipherBytes);
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var sr = new StreamReader(cs);

                return sr.ReadToEnd();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Decryption error: {ex.Message}");
                throw;
            }
        }
    }
}