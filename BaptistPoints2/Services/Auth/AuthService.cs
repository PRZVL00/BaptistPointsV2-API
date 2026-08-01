using BaptistPoints2.Data;
using BaptistPoints2.DTOs.Auth;
using BaptistPoints2.Services.Email;
using Microsoft.EntityFrameworkCore;

namespace BaptistPoints2.Services.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;

    public AuthService(AppDbContext db, IJwtService jwtService, IEmailService emailService)
    {
        _db = db;
        _jwtService = jwtService;
        _emailService = emailService;
    }

    public async Task<LoginResponse?> StudentLoginAsync(StudentLoginRequest request)
    {
        var student = await _db.Students.FirstOrDefaultAsync(s =>
            (s.Username == request.Identifier || s.StudentNumber == request.Identifier)
            && s.Status == "Active");

        if (student is null)
        {
            return null;
        }

        bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, student.PasswordHash);
        if (!passwordValid)
        {
            return null;
        }

        student.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var token = _jwtService.GenerateToken(
            userId: student.Id,
            role: "Student",
            churchId: student.CurrentChurchId,
            studentNumber: student.StudentNumber
        );

        return new LoginResponse
        {
            Token = token,
            Role = "Student",
            UserId = student.Id,
            FullName = $"{student.FirstName} {student.LastName}",
            IsFirstLogin = student.IsFirstLogin,
            ChurchId = student.CurrentChurchId
        };
    }

    public async Task<LoginResponse?> AdminLoginAsync(AdminLoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Username == request.Username
            && u.Status == "Active");

        if (user is null)
        {
            return null;
        }

        bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!passwordValid)
        {
            return null;
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var token = _jwtService.GenerateToken(
            userId: user.Id,
            role: user.Role,
            churchId: user.ChurchId
        );

        return new LoginResponse
        {
            Token = token,
            Role = user.Role,
            UserId = user.Id,
            FullName = user.Username,
            IsFirstLogin = user.IsFirstLogin,
            ChurchId = user.ChurchId
        };
    }

    public async Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ChangePasswordAsync(int userId, string role, string currentPassword, string newPassword)
    {

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
        {
            return (false, "INVALID_PASSWORD", "Password must be at least 8 characters long.");
        }

        if (role == "Student")
        {
            var student = await _db.Students.FindAsync(userId);
            if (student == null || student.Status != "Active")
            {
                return (false, "USER_NOT_FOUND", "User not found or inactive.");
            }
            bool passwordValid = BCrypt.Net.BCrypt.Verify(currentPassword, student.PasswordHash);
            if (!passwordValid)
            {
                return (false, "INVALID_CURRENT_PASSWORD", "Current password is incorrect.");
            }
            student.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword.Trim());
            student.IsFirstLogin = false;
            await _db.SaveChangesAsync();
            return (true, null, null);
        }
        else
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null || user.Status != "Active")
            {
                return (false, "USER_NOT_FOUND", "User not found or inactive.");
            }
            bool passwordValid = BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash);
            if (!passwordValid)
            {
                return (false, "INVALID_CURRENT_PASSWORD", "Current password is incorrect.");
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.IsFirstLogin = false;
            await _db.SaveChangesAsync();
            return (true, null, null);
        }
    }

    public async Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ForgotPasswordAsync(
    string email, string appBaseUrl)
    {
        // Always return the same response shape regardless of whether
        // the email exists — prevents email enumeration attacks.
        // We do the real work silently only if the email is found.

        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is not null)
        {
            // Generate a cryptographically random token — not a simple Guid,
            // which is predictable. RandomNumberGenerator gives us real entropy.
            var tokenBytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);
            var token = Convert.ToHexString(tokenBytes).ToLower();

            // Store on the user row — overwrites any previous pending reset automatically
            user.ResetToken = token;
            user.ResetTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);
            await _db.SaveChangesAsync();

            // Build the reset link — React will render this page and
            // read the token from the query string
            var resetLink = $"{appBaseUrl}/reset-password?token={token}";

            // Fire and forget is tempting here, but don't — if the email
            // fails to send, we want to surface that as an error so the
            // admin knows to try again, not silently fail
            await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
        }

        // Return success regardless — same response whether email exists or not
        return (true, null, null);
    }

    public async Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ResetPasswordAsync(
        string token, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
        {
            return (false, "INVALID_PASSWORD", "Password must be at least 8 characters.");
        }

        // Find the user who holds this exact token
        var user = await _db.Users.FirstOrDefaultAsync(u => u.ResetToken == token);

        if (user is null)
        {
            return (false, "INVALID_TOKEN", "This reset link is invalid or has already been used.");
        }

        // Check expiry — re-checked here even if frontend validated on page load,
        // because the admin may have left the page open past the window
        if (user.ResetTokenExpiresAt is null || user.ResetTokenExpiresAt < DateTime.UtcNow)
        {
            return (false, "TOKEN_EXPIRED", "This reset link has expired. Please request a new one.");
        }

        // All checks passed — update the password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.IsFirstLogin = false;     // Reset is sufficient, per your design decision
        user.ResetToken = null;        // Nullify — this link can never be used again
        user.ResetTokenExpiresAt = null;
        await _db.SaveChangesAsync();

        return (true, null, null);
    }

    public async Task<(bool Success, string? ErrorCode, string? ErrorMessage)> ResetAccountPasswordAsync(
    string targetUsername, int callerUserId, string callerRole, int? callerChurchId)
    {
        string defaultHash = BCrypt.Net.BCrypt.HashPassword("123456");

        // Check students table first — students vastly outnumber admins
        var student = await _db.Students.FirstOrDefaultAsync(s => s.Username == targetUsername);

        if (student is not null)
        {
            // Admin scope check — Admin can only reset students in their own church
            if (callerRole == "Admin" && student.CurrentChurchId != callerChurchId)
            {
                // Return the same "not found" message — don't leak that the student
                // exists but is out of scope. Same information either way to the caller.
                return (false, "NOT_FOUND", "Account not found.");
            }

            student.PasswordHash = defaultHash;
            student.IsFirstLogin = true;
            await _db.SaveChangesAsync();

            return (true, null, null);
        }

        // Not a student — check users (admins) table
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == targetUsername);

        if (user is not null)
        {
            // Admin cannot reset another Admin or SuperAdmin's password —
            // only SuperAdmin can reset user accounts
            if (callerRole == "Admin")
            {
                return (false, "FORBIDDEN", "Admins can only reset student passwords.");
            }

            user.PasswordHash = defaultHash;
            user.IsFirstLogin = true;
            await _db.SaveChangesAsync();

            return (true, null, null);
        }

        // Username not found in either table
        return (false, "NOT_FOUND", "Account not found.");
    }

}