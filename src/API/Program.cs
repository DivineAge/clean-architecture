using System.Reflection;
using Test.Common.Domain;
using Test.Common.Infrastructure;
using Test.Common.Presentation;
using Test.Common.Application;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.Run();

