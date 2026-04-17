using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Infrastructure.Consumers;
using FullStackOrders.Infrastructure.Messaging;
using FullStackOrders.Infrastructure.Persistence;
using FullStackOrders.Infrastructure.Repositories;
using FullStackOrders.Infrastructure.Sagas;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace FullStackOrders.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var defaultConnection = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection is not configured.");

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(
                    defaultConnection,
                    npgsql =>
                    {
                        npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    });
            });

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderBusPublisher, OrderBusPublisher>();

            services.AddMassTransit(x =>
            {
                x.SetKebabCaseEndpointNameFormatter();

                x.AddConsumer<OrderSubmittedConsumer>();

                x.AddSagaStateMachine<OrderStateMachine, OrderState>()
                    .EntityFrameworkRepository(r =>
                    {
                        r.ExistingDbContext<AppDbContext>();
                        r.ConcurrencyMode = ConcurrencyMode.Pessimistic;
                        r.UsePostgres();
                    });

                x.AddConfigureEndpointsCallback((context, name, cfg) =>
                {
                    cfg.UseMessageRetry(r => r.Intervals(200, 500, 1000));
                });

                var azureServiceBusConnection = configuration.GetConnectionString("AzureServiceBus");

                if (!string.IsNullOrWhiteSpace(azureServiceBusConnection))
                {
                    x.UsingAzureServiceBus((context, cfg) =>
                    {
                        cfg.Host(azureServiceBusConnection);
                        cfg.ConfigureEndpoints(context);
                    });
                }
                else
                {
                    x.UsingInMemory((context, cfg) =>
                    {
                        cfg.ConfigureEndpoints(context);
                    });
                }
            });

            return services;
        }
    }
}
