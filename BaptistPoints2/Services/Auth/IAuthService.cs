using BaptistPoints2.DTOs.Auth;

namespace BaptistPoints2.Services.Auth
{
    public interface IAuthService
    {
        Task<LoginResponse?> StudentLoginAsync(StudentLoginRequest request);
        Task<LoginResponse?> AdminLoginAsync(AdminLoginRequest request);
        Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ChangePasswordAsync(int userId, string role, string currentPassword, string newPassword);
        Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ForgotPasswordAsync(string email, string appBaseUrl);
        Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ResetPasswordAsync(string token, string newPassword);
        Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ResetAccountPasswordAsync(string targetUsername, int callerUserId, string callerRole, int? callerChurchId);
    }
}
