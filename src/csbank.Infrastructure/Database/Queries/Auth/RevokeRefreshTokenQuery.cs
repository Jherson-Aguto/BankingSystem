namespace CSBank.Infrastructure.Database.Queries;

public sealed class RevokeRefreshTokenQuery
{
    public const string Revoke =
    """
    WITH changed AS (
        UPDATE users.user_credentials
        SET refresh_token_hash = NULL, expires_at = CURRENT_TIMESTAMP, revoked_at = CURRENT_TIMESTAMP
        WHERE user_id = @userId
        RETURNING id, user_id
    ), logged AS (
        INSERT INTO audit.audit_logs(entity_name, entity_id, action, performed_by)
        SELECT 'Customer', id, 'Logout', user_id FROM changed
    )
    SELECT EXISTS (SELECT 1 FROM changed)
    """;
}
