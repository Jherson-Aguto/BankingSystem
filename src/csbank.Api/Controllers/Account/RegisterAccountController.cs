using System.Security.Claims;
using CSBank.Api.Middleware;
using CSBank.Application.Interfaces.Services;
using CSBank.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSBank.Api.Controllers;

[ApiController]
[Route("api/users")]

public class RegisterAccountsController(
    IRegisterAccountsService registerAccounts)
    : ControllerBase
{
    [Authorize]
    [HttpPost("accounts")]
    public async Task<IActionResult> DetailsAsync(
        [FromQuery, System.ComponentModel.DataAnnotations.RegularExpression("^[A-Za-z]{3}$")] string currency,
        [FromQuery, Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired] AccountTypes accountType,
        CancellationToken cancellationToken)
    {
        Guid id = Guid.Parse(
          User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        AccountDto? data = await registerAccounts.DetailsAsync(id, currency.ToUpperInvariant(), accountType, cancellationToken);

        if (data is null)
            throw new NotFoundException("Failed to register account.");

        return Ok(
            ApiResponse<AccountDto>
            .Ok(success: true,
                data));
    }
}
