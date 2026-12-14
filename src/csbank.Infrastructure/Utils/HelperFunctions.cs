using System.Data;
using CSBank.Infrastructure.Database.Connections;

namespace CSBank.Infrastructure.Utils;

public class HelperFactory(IDbConnectionFactory db)
{
    public async Task<T> TransactionOperationAsync<T>(
        Func<IDbConnection, IDbTransaction, Task<T>> operation,
        Func<T, bool>? shouldCommit = null)
    {
        using var connection = await db.CreateConnectionAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            T result = await operation(connection, transaction);

            if (shouldCommit is null || shouldCommit(result))
                transaction.Commit();
            else
                transaction.Rollback();

            return result;
        }
        catch
        {
            transaction.Rollback();

            throw;
        }
    }

    public async Task<T> OperationAsync<T>(
        Func<IDbConnection, Task<T>> operation)
    {
        using var connection = await db.CreateConnectionAsync();

        T result = await operation(connection);

        return result;
    }
}