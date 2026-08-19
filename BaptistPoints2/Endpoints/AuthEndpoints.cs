using BaptistPoints2.Common;
using BaptistPoints2.DTOs.Auth;
using BaptistPoints2.Services.Auth;
using Microsoft.Identity.Client;
using System.Security.Claims;

namespace BaptistPoints2.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/auth").WithTags("Authentication");

            group.MapPost("/student-login", async (StudentLoginRequest request, IAuthService authService) =>
            {
                var result = await authService.StudentLoginAsync(request);

                if (result is null)
                {
                    return Results.Ok(ApiResponse<LoginResponse>.Fail(
                        "INVALID_CREDENTIALS",
                        "Invalid username, student number, or paassword."));
                }

                return Results.Ok(ApiResponse<LoginResponse>.Ok(result));
            });

            group.MapPost("/admin-login", async(AdminLoginRequest request, IAuthService authService) =>
            {
                var result = await authService.AdminLoginAsync(request);

                if(result is null)
                {
                    return Results.Ok(ApiResponse<LoginResponse>.Fail(
                        "INVALID_CREDENTIALS",
                        "Invalid username or paassword."));
                }

                return Results.Ok(ApiResponse<LoginResponse>.Ok(result));
            });

            group.MapPost("/change-password", async (ChangePasswordRequest request, ClaimsPrincipal user, IAuthService authService) =>
            {
                var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst("sub");
                var roleClaim = user.FindFirst(ClaimTypes.Role);

                if (userIdClaim is null || roleClaim is null)
                {
                    return Results.Ok(ApiResponse<object>.Fail("UNAUTHORIZED", "Unable to verify identity."));
                }

                int userId = int.Parse(userIdClaim.Value);
                string role = roleClaim.Value;

                var result = await authService.ChangePasswordAsync(
                    userId, role, request.CurrentPassword, request.NewPassword);

                if (!result.Success)
                {
                    return Results.Ok(ApiResponse<object>.Fail(result.ErrorCode!, result.ErrorMessage!));
                }

                return Results.Ok(ApiResponse<object>.Ok(new { message = "Password changed successfully." }));
            })
            .RequireAuthorization();

            group.MapPost("/forgot-password", async (ForgotPasswordRequest request, HttpContext httpContext, IAuthService authService) =>
            {
                // Build the app base URL from the incoming request — works in both
                // dev (localhost:xxxx) and production without hardcoding either
                var appBaseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";

                var result = await authService.ForgotPasswordAsync(request.Email, appBaseUrl);

                // Always return the same message — no enumeration possible
                return Results.Ok(ApiResponse<object>.Ok(new
                {
                    message = "If an account with that email exists, a reset link has been sent."
                }));
            });

            group.MapPost("/reset-password", async (ResetPasswordRequest request, IAuthService authService) =>
            {
                var result = await authService.ResetPasswordAsync(request.Token, request.NewPassword);

                if (!result.Success)
                {
                    return Results.Ok(ApiResponse<object>.Fail(result.ErrorCode!, result.ErrorMessage!));
                }

                return Results.Ok(ApiResponse<object>.Ok(new
                {
                    message = "Password reset successfully. You may now log in with your new password."
                }));
            });

            group.MapPost("/reset-account-password", async (ResetAccountPasswordRequest request, ClaimsPrincipal caller, IAuthService authService) =>
            {
                var userIdClaim = caller.FindFirst(ClaimTypes.NameIdentifier)
                                   ?? caller.FindFirst("sub");
                var roleClaim = caller.FindFirst(ClaimTypes.Role);
                var churchClaim = caller.FindFirst("churchId");

                if (userIdClaim is null || roleClaim is null)
                {
                    return Results.Ok(ApiResponse<object>.Fail(
                        "UNAUTHORIZED", "Unable to verify identity."));
                }

                int callerId = int.Parse(userIdClaim.Value);
                string callerRole = roleClaim.Value;
                int? callerChurchId = churchClaim is not null
                                        ? int.Parse(churchClaim.Value)
                                        : null;

                var result = await authService.ResetAccountPasswordAsync(
                    request.Username, callerId, callerRole, callerChurchId);

                if (!result.Success)
                {
                    return Results.Ok(ApiResponse<object>.Fail(result.ErrorCode!, result.ErrorMessage!));
                }

                return Results.Ok(ApiResponse<object>.Ok(new
                {
                    message = $"Password for '{request.Username}' has been reset to default. They will be required to change it on next login."
                }));
            }).RequireAuthorization(policy => policy.RequireRole("Admin", "SuperAdmin"));
        }


    }
}
