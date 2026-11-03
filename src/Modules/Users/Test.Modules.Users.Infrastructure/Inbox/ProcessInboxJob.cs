using System.Data.Common;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Test.Common.Application.Clock;
using Test.Common.Application.Data;
using Test.Common.Application.EventBus;
using Test.Common.Infrastructure.Inbox;
using Test.Common.Infrastructure.Serialization;
using Quartz;


namespace Test.Modules.Users.Infrastructure.Inbox;

[DisallowConcurrentExecution]
internal sealed class ProcessInboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IOptions<InboxOptions> inboxOptions,
    IDateTimeProvider dateTimeProvider,
    IServiceScopeFactory serviceScopeFactory
    )
     : IJob
{
    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.CreateDbConnectionAsync();
        await using DbTransaction transaction = await connection.BeginTransactionAsync();
        IReadOnlyList<InboxMessageResponse> inboxMessages = await GetInboxMessagesAsync(connection, transaction);
        foreach (InboxMessageResponse inboxMessage in inboxMessages)
        {
            Exception? exception = null;
            try
            {
                IIntegrationEvent integrationEvent = JsonConvert.DeserializeObject<IIntegrationEvent>(
                    inboxMessage.Content,
                    SerializerSettings.Instance)!;

                using IServiceScope scope = serviceScopeFactory.CreateScope();

                IEnumerable<IIntegrationEventHandler> integrationEventHandlers = IntegrationEventHandlersFactory.GetHandlers(
                    integrationEvent.GetType(), scope.ServiceProvider, Presentation.AssemblyReference.Assembly);

                foreach (IIntegrationEventHandler integrationEventHandler in integrationEventHandlers)
                {
                    await integrationEventHandler.Handle(integrationEvent, context.CancellationToken);
                }

            }
            catch (Exception caughtException)
            {
                exception = caughtException;
            }
            await UpdateInboxMessageAsync(connection, transaction, inboxMessage, exception);

        }
        await transaction.CommitAsync(context.CancellationToken);

    }



    private async Task<IReadOnlyList<InboxMessageResponse>> GetInboxMessagesAsync(DbConnection connection, DbTransaction transaction)
    {
        string sql =
            $"""
             SELECT
                id AS {nameof(InboxMessageResponse.Id)},
                content AS {nameof(InboxMessageResponse.Content)}
             FROM users.inbox_messages
             WHERE processed_on_utc IS NULL
             ORDER BY occurred_on_utc
             LIMIT {inboxOptions.Value.BatchSize}
             FOR UPDATE
             """;

        IEnumerable<InboxMessageResponse> inboxMessages = await connection.QueryAsync<InboxMessageResponse>(
            sql,
            transaction: transaction);

        return inboxMessages.AsList();
    }
    private async Task UpdateInboxMessageAsync(DbConnection dbConnection, DbTransaction transaction, InboxMessageResponse inboxMessage, Exception? exception)
    {
        const string sql =
            """
            UPDATE users.inbox_messages
            SET processed_on_utc = @ProcessedOnUtc,
                error = @Error
            WHERE id = @Id
            """;

        await dbConnection.ExecuteAsync(
            sql,
            new
            {
                inboxMessage.Id,
                ProcessedOnUtc = dateTimeProvider.UtcNow,
                Error = exception?.ToString()
            },
            transaction);
    }

    internal sealed record InboxMessageResponse(Guid Id, string Content);
}
