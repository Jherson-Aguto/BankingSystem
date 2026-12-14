using CSBank.Application.Interfaces.IRepositories;
using CSBank.Application.Interfaces.Services;
using CSBank.Application.Models;

namespace CSBank.Application.Services;

public class AuthService(
    IPasswordService passwordService,
    IReadUserRepository readUser,
    IToken createToken,
    ISaveRefreshTokenRepository saveRefreshToken,
    IRevokeRefreshTokenRepository revoke)
    : IAuthService
{
    public async Task<(string? accessToken, string? refreshToken)> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken)
    {
        UserCredentials? result = await readUser.ByEmailAsync(email, cancellationToken);

        if (result?.PasswordHash is null)
            return (null, null);

        var userClaims = new UserClaimsDto(
            Email: email,
            UserId: result.UserId,
            Role: result.Role
        );

        bool verdict = passwordService.Verify(password, result.PasswordHash);

        if (!verdict)
            return (null, null);

        string accessToken = createToken.CreateAccessTokenAsync(userClaims);
        string refreshToken = createToken.CreateRefreshTokenAsync();

        string refreshTokenHash = createToken.ConvertToHash(refreshToken);
        bool saved = await saveRefreshToken.SaveRefreshTokenAsync(
            refreshTokenHash,
            result.UserId,
            cancellationToken);

        if (!saved) return (null, null);

        return (accessToken: accessToken, refreshToken: refreshToken);
    }

    public async Task<bool> LogoutAsync(Guid userId, CancellationToken cancellationToken)
    {
        await revoke.RevokeRefreshTokenAsync(userId, cancellationToken);

        return true;
    }

    public async Task<string[]?> RefreshTokenAsync(
        string email,
        string refreshToken,
        CancellationToken cancellationToken)
    {
        UserCredentials? user = await readUser.ByEmailAsync(email, cancellationToken);

        if (user is null || user.RefreshTokenHash is null)
            return null;

        string refreshTokenHash = createToken.ConvertToHash(refreshToken);

        if (user.RefreshTokenHash != refreshTokenHash)
            return null;

        var userClaims = new UserClaimsDto(
            Email: email,
            UserId: user.UserId,
            Role: user.Role
        );

        string next = createToken.CreateRefreshTokenAsync();
        bool rotated = await saveRefreshToken.SaveRefreshTokenAsync(
            createToken.ConvertToHash(next), user.UserId, cancellationToken, refreshTokenHash);

        return rotated ? [createToken.CreateAccessTokenAsync(userClaims), next] : null;
    }
}
