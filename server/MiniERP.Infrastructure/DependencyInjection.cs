using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniERP.Infrastructure.Settings;
using MiniERP.Application.Interfaces;
using MiniERP.Infrastructure.Data;
using MiniERP.Infrastructure.Services;
using MiniERP.Core.Interfaces;
using MiniERP.Infrastructure.Repositories;

namespace MiniERP.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Configurar DbContext
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<ISecurityLogService, SecurityLogService>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Obtener sección JwtSettings
            var jwtSection = configuration.GetSection("JwtSettings");

            // Configurar JwtSettings
            services.Configure<JwtSettings>(jwtSection);

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
