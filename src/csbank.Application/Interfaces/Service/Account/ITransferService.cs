using CSBank.Application.Models;

namespace CSBank.Application.Interfaces.Services;

public interface ITransferFundService
{
    Task<TransactionDto?> TransferFund(
        RequestTransferDto requestTransferDto,
        Guid customerId,
        CancellationToken cancellationToken);
}