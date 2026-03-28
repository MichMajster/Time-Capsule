using System.ComponentModel.DataAnnotations;

namespace TimeCapsule.Models.DTOs.Capsules
{
    public class CreateCapsuleRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(5000, MinimumLength = 10)]
        public string Content { get; set; }

        [Required]
        public DateTime UnlockDate { get; set; }

        [Required]
        public string AccessLevel { get; set; } // "Private", "Friends", "Public"
    }
}