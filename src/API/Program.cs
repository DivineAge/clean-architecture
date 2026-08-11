using System.Reflection;
using Test.Common.Domain;
using Test.Common.Infrastructure;
using Test.Common.Presentation;
using Test.Common.Application;
using Test.Common.Presentation.EndpointExtension;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);




WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthentication();

app.MapEndpoints();

app.Run();

