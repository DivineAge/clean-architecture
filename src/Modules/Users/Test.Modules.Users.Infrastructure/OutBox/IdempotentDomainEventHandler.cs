
using System.Data.Common;
using Dapper;
using Test.Common.Application.Data;
using Test.Common.Application.Messaging;
using Test.Common.Domain;
using Test.Common.Infrastructure.Outbox;

namespace Test.Modules.Users.Infrastructure.OutBox;

internal sealed class IdempotentDomainEventHandler<TDomainEvent>(
    IDomainEventHandler<TDomainEvent> decorated,
    IDbConnectionFactory dbConnectionFactory
) : DomainEventHandler<TDomainEvent> where TDomainEvent : IDomainEvent
{
    public override async Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.CreateDbConnectionAsync(cancellationToken);

        var outboxMessageConsumer = new OutboxMessageConsumer(domainEvent.Id, decorated.GetType().Name);
        if (await outboxMessageConsumerExistasync(connection, outboxMessageConsumer))
        {
            return;
        }
        await decorated.Handle(domainEvent, cancellationToken);
        await InsertOutboxConsumerAsync(connection, outboxMessageConsumer);
    }
    private async Task<bool> outboxMessageConsumerExistasync(DbConnection connection, OutboxMessageConsumer outboxMessageConsumer)
    {
        const string sql = """
        SELECT EXISTS(
            SELECT 1
            FROM users.outbox_message_consumers
                WHERE outbox_message_id = @OutboxMessageId AND
                      name = @Name
        )
        """;
        return await connection.ExecuteScalarAsync<bool>(sql, outboxMessageConsumer);
    }
    private static async Task InsertOutboxConsumerAsync(
        DbConnection dbConnection,
        OutboxMessageConsumer outboxMessageConsumer)
    {
        const string sql =
            """
            INSERT INTO users.outbox_message_consumers(outbox_message_id, name)
            VALUES (@OutboxMessageId, @Name)
            """;

        await dbConnection.ExecuteAsync(sql, outboxMessageConsumer);
    }
}


