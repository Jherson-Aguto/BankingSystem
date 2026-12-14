namespace CSBank.Application.Interfaces.IRepositories;

public interface ISaveRefreshTokenRepository
{
    Task<bool> SaveRefreshTokenAsync(
        string refreshTokenHash,
        Guid userId,
        CancellationToken cancellationToken,
        string? expectedHash = null);
}
