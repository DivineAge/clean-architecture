using Dapper;
using Test.Common.Application.Caching;
using Test.Common.Application.Clock;
using Test.Common.Application.Data;
using Test.Common.Application.EventBus;
using Test.Common.Infrastructure.Caching;
using Test.Common.Infrastructure.Clock;
using Test.Common.Infrastructure.Data;
using Test.Common.Infrastructure.Outbox;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Quartz;
using StackExchange.Redis;


namespace Test.Common.Infrastructure;

public static class InfrastructureConfiguration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        Action<IRegistrationConfigurator>[] moduleConfigureConsumers,
        string databaseConnectionString,
        string redisConnectionString,
        string kafkaBootstrapServers = "0")
    {

        services.TryAddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.TryAddSingleton<IEventBus, EventBus.EventBus>();

        services.TryAddSingleton<InsertOutboxMessagesInterceptor>();

        NpgsqlDataSource npgsqlDataSource = new NpgsqlDataSourceBuilder(databaseConnectionString).Build();
        services.TryAddSingleton(npgsqlDataSource);

        services.TryAddScoped<IDbConnectionFactory, DbConnectionFactory>();
        try
        {
            IConnectionMultiplexer connectionMultiplexer = ConnectionMultiplexer.Connect(redisConnectionString);
            services.TryAddSingleton(connectionMultiplexer);

            services.AddStackExchangeRedisCache(options =>
                options.ConnectionMultiplexerFactory = () => Task.FromResult(connectionMultiplexer));
        }
        catch
        {
            services.AddDistributedMemoryCache();
        }

        services.TryAddSingleton<ICacheService, CacheService>();

        services.AddMassTransit(configure =>
        {
            foreach (Action<IRegistrationConfigurator> configureConsumers in moduleConfigureConsumers)
            {
                configureConsumers(configure);
            }

            configure.SetKebabCaseEndpointNameFormatter();

            //   configure.UsingRabbitMq((context, cfg) =>
            //     {
            //         cfg.Host(new Uri(rabbitMqSettings.Host), h =>
            //         {
            //             h.Username(rabbitMqSettings.Username);
            //             h.Password(rabbitMqSettings.Password);
            //         });

            //         cfg.ConfigureEndpoints(context);
            //     });



            // configure.AddRider(rider =>
            // {
            //     rider.UsingKafka((context, k) =>
            //     {
            //         k.Host(kafkaBootstrapServers);
            //     });
            // });


            configure.UsingInMemory((context, cfg) =>
            {
                cfg.ConfigureEndpoints(context);
            });


        });
        return services;
    }

}
