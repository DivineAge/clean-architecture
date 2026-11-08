using System.Reflection;
using Test.Common.Infrastructure;
using Test.Common.Presentation.Endpoints;
using API.Extensions;
using API.Middleware;
using Serilog;
using Test.Modules.Users.Infrastructure;
using Test.Common.Application;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, loggerConfig) => loggerConfig.ReadFrom.Configuration(context.Configuration));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();


Assembly[] moduleApplicationAssemblies = [
    Test.Modules.Users.Application.AssemblyReference.Assembly,
];
builder.Services.AddApplication(moduleApplicationAssemblies);

string databaseConnectionString = builder.Configuration.GetConnectionString("Database") ?? throw new InvalidOperationException("Database connection string is not configured.");
string redisConnectionString = builder.Configuration.GetConnectionString("Cache") ?? throw new InvalidOperationException("Redis connection string is not configured.");
string kafkaBootstrapServers = builder.Configuration["Kafka:BootstrapServers"] ?? throw new InvalidOperationException("Kafka bootstrap servers are not configured.");

builder.Services.AddInfrastructure([], databaseConnectionString, redisConnectionString, kafkaBootstrapServers);


builder.Services.AddHealthChecks()
    .AddNpgSql(databaseConnectionString)
    .AddRedis(redisConnectionString);

builder.Configuration.AddModuleConfiguration(["users"]);

builder.Services.AddUsersModule(builder.Configuration);


WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.ApplyMigrations();
}
app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthentication();

app.MapEndpoints();

app.Run();
