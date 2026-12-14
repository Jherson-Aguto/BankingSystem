using CSBank.Application.Interfaces.IRepositories;
using CSBank.Application.Interfaces.Services;
using CSBank.Application.Models;

namespace CSBank.Application.Services;

public class ReadUserService(IReadUserRepository read) : IReadUserService
{
    public async Task<UserDetailsDto?> ByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await read.ByIdAsync(id, cancellationToken);
    }
}