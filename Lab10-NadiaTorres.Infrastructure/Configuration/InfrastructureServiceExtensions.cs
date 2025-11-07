using Lab11_NadiaTorres.Application.Interfaces;
using Lab11_NadiaTorres.Infrastructure.Adapters.Repositories;
using Lab11_NadiaTorres.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab11_NadiaTorres.Infrastructure.Configuration;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Register infrastructure services here
        
        // Configuración de la conexión a la base de datos
        services.AddDbContext<dbContextnLab11>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        });
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        return services;
    }
}