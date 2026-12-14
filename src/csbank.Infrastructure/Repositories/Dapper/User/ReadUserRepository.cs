using CSBank.Infrastructure.Database.Queries;
using CSBank.Infrastructure.Utils;
using CSBank.Application.Interfaces.IRepositories;
using CSBank.Application.Models;
using Dapper;

namespace CSBank.Infrastructure.Repositories.Dapper;

public class ReadUserRepository(
    HelperFactory db)
    : IReadUserRepository
{
    public async Task<UserDetailsDto?> ByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.OperationAsync(
            async (connection) =>
            {
                var data = (await connection.QueryAsync<
                        CustomerDto,
                        PrivateInfoDto,
                        UserDetailsDto>
                            (new CommandDefinition(ReadUser.ById, new { id }, commandTimeout: 30, cancellationToken: cancellationToken),
                            (CustomerDto, PrivateInfoDto) =>
                                new UserDetailsDto(CustomerDto, PrivateInfoDto),
                            splitOn: "CustomerId"))
                        .SingleOrDefault();

                return data;
            }
        );
    }

    public async Task<UserCredentials?> ByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await db.OperationAsync(
            async (connection) =>
            {
                var command = new CommandDefinition(
                    commandText: ReadUser.ByEmail,
                    parameters: new { email },
                    cancellationToken: cancellationToken,
                    commandTimeout: 30
                );

                return await connection.QuerySingleOrDefaultAsync<UserCredentials>(command);
            }
        );
    }
}



