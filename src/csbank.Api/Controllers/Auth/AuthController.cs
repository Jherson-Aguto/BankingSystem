using System.Security.Claims;
using CSBank.Api.Middleware;
using CSBank.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSBank.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("public")]
    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync(
        [FromForm, System.ComponentModel.DataAnnotations.EmailAddress, System.ComponentModel.DataAnnotations.MaxLength(254)] string email,
        [FromForm, CSBank.Application.Models.PasswordLength] string password,
        CancellationToken cancellationToken)
    {
        if (email is null || password is null)
            throw new ValidationException("Email and Password is required");

        (string? a, string? b) = await authService.LoginAsync(email, password, cancellationToken);

        if (a is null || b is null)
            throw new UnauthorizedException("Invalid email or password!");

        string accessToken = a;
        string refreshToken = b;

        return Ok(
            ApiResponse<string[]>.Ok(
                success: true,
                data: [accessToken, refreshToken]
            ));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken)
    {
        Guid userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        bool verdict = await authService.LogoutAsync(userId, cancellationToken);

        if (!verdict)
            throw new UnauthorizedException("You must be logged in to do that.");

        return Ok(
            ApiResponse<bool>.Ok(
                success: true,
                data: true
            )
        );
    }

    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("public")]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshTokenAsync(
        [FromBody, System.ComponentModel.DataAnnotations.MaxLength(128)] string refreshToken,
        [FromQuery, System.ComponentModel.DataAnnotations.EmailAddress, System.ComponentModel.DataAnnotations.MaxLength(254)] string email,
        CancellationToken cancellationToken)
    {
        var result = await authService.RefreshTokenAsync(email, refreshToken, cancellationToken);

        if (result is null)
            throw new UnauthorizedException("Session expired.");

        return Ok(
            ApiResponse<string[]>.Ok(
                success: true,
                data: result
            )
        );
    }
}
