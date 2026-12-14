namespace CSBank.Infrastructure.Database.Queries;

public sealed class ReadTransactionHistory
{
    public const string QueryOffSet =
    """
    SELECT
        th.id,
        th.account_id AS AccountId,
        th.transaction_type::transactions.transaction_types::text AS TransactionType,
        th.amount,
        th.balance_before AS BalanceBefore,
        th.balance_after As BalanceAfter,
        th.reference_number AS ReferenceNumber,
        th.description,
        th.created_at AS CreatedAt
    FROM transactions.transaction_history th
    JOIN accounts.account_details ad ON ad.id = th.account_id
    WHERE account_id = @AccountId
    AND ad.customer_id = @customerId
    ORDER BY th.created_at DESC, th.id DESC
    OFFSET @offSet
    LIMIT @pageSize
    """;
}
