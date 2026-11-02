
using Test.Common.Application.Messaging;

namespace Modules.Test.Modules.Users.Application.Users.CreateUser;

public sealed record CreateUserCommand(string FirstName, string LastName, string Email) : ICommand<Guid>;
