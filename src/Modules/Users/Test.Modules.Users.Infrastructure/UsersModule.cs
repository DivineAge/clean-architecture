using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Modules.Users.Test.Modules.Users.Domain;
using Test.Common.Infrastructure.Outbox;
using Test.Modules.Users.Application.Abstractions.Data;
using Test.Modules.Users.Infrastructure.Database;
using Test.Modules.Users.Infrastructure.OutBox;
using Test.Modules.Users.Infrastructure.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Test.Common.Infrastructure;
using Test.Common.Application.Messaging;
using Quartz;
using Test.Modules.Users.Infrastructure.Outbox;
using Test.Modules.Users.Infrastructure.Inbox;
using Test.Common.Application.EventBus;

namespace Test.Modules.Users.Infrastructure;

public static class UsersModule
{

    public static IServiceCollection AddUsersModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDomainEventHandlers();

        services.AddIntegrationEventHandlers();
        services.AddDomainEventHandlers();


        services.AddInfrastructure(configuration);

        return services;
    }

    private static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<UsersDbContext>((sp, options) =>
    options
        .UseNpgsql(
            configuration.GetConnectionString("Database"),
            npgsqlOptions => npgsqlOptions
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Users))
        .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>()));
        // .UseSnakeCaseNamingConvention())
        ;

        services.AddScoped<IUserRepository, UserRespository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<UsersDbContext>());

        services.AddOutboxConfiguration(configuration);

        services.AddInboxConfiguration(configuration);


        return services;
    }
    private static void AddDomainEventHandlers(this IServiceCollection services)
    {
        Type[] domainEventHandlers = Application.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IDomainEventHandler)))
            .ToArray();

        foreach (Type domainEventHandler in domainEventHandlers)
        {
            services.TryAddScoped(domainEventHandler);

            Type domainEvent = domainEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentDomainEventHandler<>).MakeGenericType(domainEvent);

            // services.Decorate(domainEventHandler, closedIdempotentHandler);

        }
    }
    private static void AddIntegrationEventHandlers(this IServiceCollection services)
    {
        Type[] integrationEventHandlers = Presentation.AssemblyReference.Assembly
            .GetTypes()
            .Where(t => t.IsAssignableTo(typeof(IIntegrationEventHandler)))
            .ToArray();

        foreach (Type integrationEventHandler in integrationEventHandlers)
        {
            services.TryAddScoped(integrationEventHandler);

            Type integrationEvent = integrationEventHandler
                .GetInterfaces()
                .Single(i => i.IsGenericType)
                .GetGenericArguments()
                .Single();

            Type closedIdempotentHandler = typeof(IdempotentIntegrationEventHandler<>).MakeGenericType(integrationEvent);

            // services.Decorate(integrationEventHandler, closedIdempotentHandler);
        }
    }
    private static void AddOutboxConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OutboxOptions>(configuration.GetSection("Users:Outbox"));
        int intervalInSeconds = configuration.GetValue<int>("Users:Outbox:IntervalInSeconds");

        services.AddQuartz(q =>
        {
            var jobKey = new JobKey(typeof(ProcessOutboxJob).FullName!);

            q.AddJob<ProcessOutboxJob>(j => j.WithIdentity(jobKey));

            q.AddTrigger(t => t
                .ForJob(jobKey)
                .WithSimpleSchedule(s => s
                    .WithInterval(TimeSpan.FromSeconds(intervalInSeconds))
                    .RepeatForever()));
        });
    }
    private static void AddInboxConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<InboxOptions>(configuration.GetSection("Users:Inbox"));
        int intervalInSeconds = configuration.GetValue<int>("Users:Inbox:IntervalInSeconds");

        services.AddQuartz(q =>
        {
            var jobKey = new JobKey(typeof(ProcessInboxJob).FullName!);

            q.AddJob<ProcessInboxJob>(j => j.WithIdentity(jobKey));

            q.AddTrigger(t => t
                .ForJob(jobKey)
                .WithSimpleSchedule(s => s
                    .WithInterval(TimeSpan.FromSeconds(intervalInSeconds))
                    .RepeatForever()));
        });
    }
}


