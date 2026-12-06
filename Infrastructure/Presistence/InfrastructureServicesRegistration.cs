using DominLayer;
using DominLayer.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;
using ServiceAbstraction;
using StackExchange.Redis;

namespace Persistence
{
    public static class InfrastructureServicesRegistration
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>(_ =>
            {
                var connectionString = configuration.GetConnectionString("RedisConnectionString")!;
                return ConnectionMultiplexer.Connect(connectionString);
            });

            services.AddScoped<IBasketRepository, BasketRepository>();
            return services;
        }
    }
}
