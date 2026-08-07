using AuthService.Features.Auth.Login;
using AuthService.Features.Auth.Register;
using AuthService.Infrastructure.Database;
using AuthService.Infrastructure.Repositories;
using AuthService.Infrastructure.Security;
using AuthService.Repositories;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AuthService.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Database
        services.AddSingleton<IDbConnectionFactory,SqlConnectionFactory>();

        // Repositories
        services.AddScoped<IUserRepository,UserRepository>();
        services.AddScoped<IRefreshTokenRepository,RefreshTokenRepository>();

        // Register
        services.AddScoped<IValidator<RegisterRequest>, RegisterValidator>();
        services.AddScoped<RegisterHandler>();

        // Security
        services.AddSingleton<IPasswordHasher,BCryptPasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();

        // Login
        services.AddScoped<IValidator<LoginRequest>, LoginValidator>();
        services.AddScoped<LoginHandler>();

        return services;
    }
}