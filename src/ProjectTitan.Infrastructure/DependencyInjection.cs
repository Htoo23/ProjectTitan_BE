using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectTitan.Application.Interfaces;
using ProjectTitan.Application.Models;
using ProjectTitan.Infrastructure.Data;
using ProjectTitan.Infrastructure.Services;

namespace ProjectTitan.Infrastructure
{
    /// <summary>
    /// Registers infrastructure services into the dependency injection container.
    /// This extension method centralizes the wiring of EF Core, Redis, JWT and
    /// other implementations used by the application.
    /// </summary>
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Configure EF Core with SQL Server.  The connection string should point
            // to your SQL Server instance (e.g. localdb or SQL Express).  See
            // appsettings.json for an example.
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Register the application DB context abstraction
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // Bind JWT settings.  We use the Action overload to avoid relying on
            // Microsoft.Extensions.Options.ConfigurationExtensions (which may not
            // be imported in the project).  This binds the configuration
            // section "Jwt" onto the JwtSettings object.
            services.Configure<JwtSettings>(options => configuration.GetSection("Jwt").Bind(options));

            // Register services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddSingleton<ITokenService, JwtTokenService>();

            // Note: Redis connections and other infrastructure (e.g. webhooks) could
            // be registered here as needed.

            return services;
        }
    }
}