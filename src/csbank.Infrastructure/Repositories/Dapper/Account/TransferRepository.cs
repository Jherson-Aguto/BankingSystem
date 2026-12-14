using CSBank.Application.Mapper;
using CSBank.Application.Models;
using CSBank.Infrastructure.Database.Queries;
using CSBank.Infrastructure.Utils;
using CSBank.Application.Interfaces.IRepositories;
using Dapper;

namespace CSBank.Infrastructure.Repositories.Dapper;

public class TransferFundRepository(HelperFactory db) : ITransferFundRepository
{
    public async Task<TransactionDto?> TransferFund(
        RequestTransferDto requestTransferDto,
        string ReferenceNumber,
        Guid customerId,
        CancellationToken cancellationToken)
    {
        return await db.TransactionOperationAsync(
            async (connection, transaction) =>
            {
                var parameters = new DynamicParameters(
                    MapAccount.ToParameters(requestTransferDto, ReferenceNumber));
                parameters.Add("customerId", customerId);

                var command = new CommandDefinition(
                    commandText: TransferQuery.Transfer,
                    parameters: parameters,
                    transaction: transaction,
                    commandTimeout: 60,
                    cancellationToken: cancellationToken
                );

                return await connection.QuerySingleOrDefaultAsync<TransactionDto>(command);
            },
            shouldCommit: result => result is not null
        );
    }
}