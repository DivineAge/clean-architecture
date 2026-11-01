using Test.Common.Application.EventBus;
using MassTransit;

namespace Test.Common.Infrastructure.EventBus;

internal sealed class EventBus(IBus bus) : IEventBus
{
    public async Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default)
     where T : IntegrationEvent
    {
        await bus.Publish(integrationEvent, cancellationToken);
    }
}
