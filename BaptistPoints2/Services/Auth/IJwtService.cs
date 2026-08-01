namespace BaptistPoints2.Services.Auth
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string role, int? churchId, string? studentNumber = null);
    }
}
