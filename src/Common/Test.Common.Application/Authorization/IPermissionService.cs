using Test.Common.Domain;

namespace Test.Common.Application.Authorization;

public interface IPermissionService
{
    Task<Result<PermissionResponse>> GetUserPermission(string userId);

}
