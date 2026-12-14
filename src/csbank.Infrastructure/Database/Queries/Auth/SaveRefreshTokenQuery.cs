namespace CSBank.Infrastructure.Database.Queries;

public sealed class SaveRefreshTokenQuery
{
    public const string save =
    """
    WITH changed AS (
        UPDATE users.user_credentials
        SET refresh_token_hash = @refreshTokenHash,
            expires_at = CURRENT_TIMESTAMP + INTERVAL '7 days',
            revoked_at = NULL
        WHERE user_id = @userId
          AND (@expectedHash::text IS NULL OR
               (refresh_token_hash = @expectedHash AND revoked_at IS NULL AND expires_at > clock_timestamp()))
        RETURNING id, user_id
    ), logged AS (
        INSERT INTO audit.audit_logs(entity_name, entity_id, action, performed_by)
        SELECT 'Customer', id, 'Login', user_id FROM changed
    )
    SELECT EXISTS (SELECT 1 FROM changed)
    """;
}
