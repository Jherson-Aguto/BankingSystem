using CSBank.Api.Middleware;
using CSBank.Application.Interfaces.Services;
using CSBank.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace CSBank.Api.Controllers;

[ApiController]
[Route("api/users")]
public class RegisterUserController(IRegisterCustomerService _register) : ControllerBase
{
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("public")]
    [HttpPost("")]
    public async Task<IActionResult> Register([FromBody] RequestUserDetailsDto requestUserDetailsDto, CancellationToken cancellationToken)
    {
        var result = await _register.CustomerAsync(requestUserDetailsDto, cancellationToken);

        if (result is null)
            throw new NotFoundException("Cannot register information.");

        return Ok(ApiResponse<UserDetailsDto?>
            .Ok(
                success: true,
                data: result));
    }
}
