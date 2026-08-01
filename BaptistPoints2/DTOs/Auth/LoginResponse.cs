namespace BaptistPoints2.DTOs.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public bool IsFirstLogin { get; set; }
        public int? ChurchId { get; set; }
    }
}
