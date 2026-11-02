
using Modules.Test.Modules.Users.Application.Users.CreateUser;
using Modules.Users.Test.Modules.Users.Domain;
using Test.Common.Application.Messaging;
using Test.Common.Domain;
using Test.Modules.Users.Application.Abstractions.Data;

namespace Test.Modules.Users.Application.Users.CreateUser;

internal sealed class CreateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork) : ICommandHandler<CreateUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        User user = User.Create(request.FirstName, request.LastName, request.Email);

        userRepository.Insert(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}