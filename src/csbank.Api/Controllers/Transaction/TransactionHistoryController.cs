using System.Security.Claims;
using CSBank.Api.Middleware;
using CSBank.Application.Interfaces.Services;
using CSBank.Application.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CSBank.Api.Controllers;

[ApiController]
[Route("api/histories")]
public class TransactionHistory(
    IReadTransactionHistory readTransaction
    ) : ControllerBase
{
    [Authorize]
    [HttpGet("{accountId:guid}")]
    public async Task<IActionResult> ReadTransactionHistoryAsync(
        [FromRoute] Guid accountId,
        [FromQuery] int pageNumber, CancellationToken cancellationToken
    )
    {
        if (pageNumber is < 1 or > (int.MaxValue / 10 + 1))
            throw new ValidationException("Invalid page number");

        Guid customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var results = await readTransaction.ReadTransactionHistoryAsync(accountId, customerId, pageNumber, cancellationToken);

        if (results is null)
            throw new NotFoundException("No transaction histories found");

        return Ok(
            ApiResponse<IEnumerable<TransactionDto?>?>.Ok(
                success: true,
                data: results
            ));
    }
}
