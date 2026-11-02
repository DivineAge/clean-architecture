using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Modules.Users.Test.Modules.Users.Domain;
using Test.Common.Domain;

namespace Modules.Users.Test.Modules.Users.Domain;

public sealed class User : Entity
{
    private User()
    {

    }
    public Guid Id { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }

    public static User Create(string firstName, string lastName, string email)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            Email = email
        };

        user.Raise(new UserCreatedDomainEvent(user.Id));

        return user;
    }
}