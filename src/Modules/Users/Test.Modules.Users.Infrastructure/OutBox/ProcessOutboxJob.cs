using System.Data;
using System.Data.Common;
using Dapper;
using Test.Common.Application.Clock;
using Test.Common.Application.Data;
using Test.Common.Application.Messaging;
using Test.Common.Domain;
using Test.Common.Infrastructure.Outbox;
using Test.Common.Infrastructure.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Quartz;
using Test.Modules.Users.Infrastructure.OutBox;

namespace Test.Modules.Users.Infrastructure.Outbox;

[DisallowConcurrentExecution]
internal sealed class ProcessOutboxJob(
    IDbConnectionFactory dbConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<OutboxOptions> outboxOptions
    ) : IJob
{
    private const string ModuleName = "Users";

    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
