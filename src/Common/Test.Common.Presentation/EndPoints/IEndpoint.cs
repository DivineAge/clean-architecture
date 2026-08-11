using Microsoft.AspNetCore.Routing;

namespace Test.Common.Presentation.Endpoint;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
