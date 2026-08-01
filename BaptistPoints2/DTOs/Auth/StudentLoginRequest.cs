namespace BaptistPoints2.DTOs.Auth
{
    public class StudentLoginRequest
    {
        public string Identifier { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
