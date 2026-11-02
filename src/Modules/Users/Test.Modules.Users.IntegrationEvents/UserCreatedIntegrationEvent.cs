

using Test.Common.Application.EventBus;

namespace Test.Modules.Users.IntegrationEvents;

public sealed class UserCreatedIntegrationEvent : IntegrationEvent
{
    public UserCreatedIntegrationEvent(Guid id, DateTime occuredOnUTC, Guid userId, string firstName, string lastName, string email) : base(id, occuredOnUTC)
    {
        UserId = userId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
    public Guid UserId { get; init; }
    public string FirstName { get; init; }
    public string LastName { get; init; }
    public string Email { get; init; }
}
