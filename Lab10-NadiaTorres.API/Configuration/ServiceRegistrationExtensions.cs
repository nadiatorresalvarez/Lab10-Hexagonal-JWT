using System.Text;
using Lab11_NadiaTorres.Infrastructure.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Lab11_NadiaTorres.API.Configuration;

public static class ServiceRegistrationExtensions
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register application services here
        services.AddHttpContextAccessor();
        
        // Pass configuration to AddInfrastructureServices
        services.AddInfrastructureServices(configuration);
        
        // Configuración de autenticación JWT
        var secretKey = configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("Jwt:SecretKey no está configurado.");
        if (secretKey.Length < 32)
        {
            throw new InvalidOperationException("Jwt:SecretKey debe tener al menos 32 caracteres para seguridad HMACSHA256.");
        }
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"] ?? "local",
                    ValidAudience = configuration["Jwt:Audience"] ?? "local",
                    IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(secretKey))
                };
            });
        return services;
    }
}