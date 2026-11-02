using Test.Common.Application.Messaging;

namespace Test.Modules.Users.Application.Users.GetUser;

public sealed record GetUserQuery(Guid Id) : IQuery<UserResponse>;



