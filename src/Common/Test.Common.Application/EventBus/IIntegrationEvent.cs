
namespace Test.Common.Application.EventBus;

public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTime OccuredOnUTC { get; }

}
