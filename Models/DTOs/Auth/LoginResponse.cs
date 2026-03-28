namespace TimeCapsule.API.Models.DTOs
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string UserId { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public DateTime Expires { get; set; }
    }
}