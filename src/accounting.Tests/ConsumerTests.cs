using Npgsql;
using Xunit;

namespace Accounting;

public class ConsumerTests
{
    [Fact]
    public void IsDuplicateOrderInsert_ReturnsTrue_ForOrderPrimaryKeyViolation()
    {
        var exception = CreateException(PostgresErrorCodes.UniqueViolation, "order", "order_pkey");

        Assert.Equal("order", exception.TableName);
        Assert.Equal("order_pkey", exception.ConstraintName);
        Assert.True(Consumer.IsDuplicateOrderInsert(exception));
    }

    [Fact]
    public void IsDuplicateOrderInsert_ReturnsFalse_ForOtherUniqueViolations()
    {
        var exception = CreateException(PostgresErrorCodes.UniqueViolation, "shipping", "shipping_pkey");

        Assert.False(Consumer.IsDuplicateOrderInsert(exception));
    }

    [Fact]
    public void IsDuplicateOrderInsert_ReturnsFalse_ForNonUniqueViolation()
    {
        var exception = CreateException(PostgresErrorCodes.ForeignKeyViolation, "orderitem", "orderitem_order_id_fkey");

        Assert.False(Consumer.IsDuplicateOrderInsert(exception));
    }

    private static PostgresException CreateException(string sqlState, string tableName, string constraintName) =>
        new(
            severity: "ERROR",
            invariantSeverity: "ERROR",
            sqlState: sqlState,
            messageText: "message",
            detail: string.Empty,
            schemaName: "accounting",
            tableName: tableName,
            constraintName: constraintName);
}
