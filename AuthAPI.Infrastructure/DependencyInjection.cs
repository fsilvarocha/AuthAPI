using AuthAPI.Application.Services;
using AuthAPI.Core.Interfaces;
using AuthAPI.Infrastructure.Data;
using AuthAPI.Infrastructure.Repositories;
using AuthAPI.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using rabbitmq.service;

namespace AuthAPI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure Database
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

            // Dependency Injection
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddSingleton<RabbitMqBus>();
            services.AddHostedService<Messaging.OrdersConsumer>();

            return services;
        }
    }
}