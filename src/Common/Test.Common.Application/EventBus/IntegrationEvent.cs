
namespace Test.Common.Application.EventBus;

public class IntegrationEvent : IIntegrationEvent
{
    protected IntegrationEvent(Guid id, DateTime occuredOnUTC)
    {
        Id = id;
        OccuredOnUTC = occuredOnUTC;
    }
    public Guid Id { get; init; }

    public DateTime OccuredOnUTC { get; init; }
}
