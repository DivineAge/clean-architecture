using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Test.Common.Domain;

namespace Modules.Users.Test.Modules.Users.Domain
{
    public sealed class UserCreatedDomainEvent(Guid userId) : DomainEvent
    {
        public Guid UserId { get; init; } = userId;
    }
}