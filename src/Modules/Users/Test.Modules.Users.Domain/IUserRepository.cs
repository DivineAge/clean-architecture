using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Modules.Users.Test.Modules.Users.Domain
{
    public interface IUserRepository
    {
        Task<User?> GetAsync(Guid id, CancellationToken cancellationToken = default);
        void Insert(User user);
    }
}