using MediatR;
using Modules.Users.Test.Modules.Users.Domain;
using Test.Common.Application.EventBus;
using Test.Common.Application.Messaging;
using Test.Common.Domain;
using Test.Modules.Users.Application.Users.GetUser;
using Test.Modules.Users.IntegrationEvents;

namespace Modules.Users.Test.Modules.Users.Application.Users.CreateUser;

internal sealed class CreateUserDomainEventHandler(ISender sender, IEventBus bus) : DomainEventHandler<UserCreatedDomainEvent>
{
    public override async Task Handle(UserCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Result<UserResponse> result = await sender.Send(new GetUserQuery(domainEvent.UserId), cancellationToken);

        if (result.IsFailure)
        {
            throw new InvalidOperationException($"User with id {domainEvent.UserId} was not found.");
        }
        await bus.PublishAsync(
            new UserCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                result.value.Id,
                result.value.FirstName,
                result.value.LastName,
                result.value.Email)
            , cancellationToken);
    }
}

