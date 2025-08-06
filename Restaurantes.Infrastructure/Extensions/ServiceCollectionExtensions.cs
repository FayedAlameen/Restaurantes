using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Repositries;
using Restaurantes.Infrastructure.Persistency;
using Restaurantes.Infrastructure.Repositries;
using Restaurantes.Infrastructure.Seeders;
using Microsoft.AspNetCore.Identity;


namespace Restaurantes.Infrastructure.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddInfrastructer(this IServiceCollection services, IConfiguration configuration) 
        {
            var connectionString = configuration.GetConnectionString("RestauratesDb");
            services.AddDbContext<RestaurantesDbContext>(options => 
            options.UseSqlServer(connectionString).EnableSensitiveDataLogging());

            //services<User>
            //    .AddEntityFrameWorkStores<RestaurantesDbContext>();
            //services
            //    .AddIdentityApiEndpoints<User>()
            //    .AddEntityFrameworkStores<RestaurantesDbContext>();
            //services.addidentity
            

            services.AddScoped<IRestauranteSeeder, RestauranteSeeder>();
            services.AddScoped<IRestaurantesRepository, RestaurantesRepository>();
            services.AddScoped<IDishesRepository, DishesRepository>();
        }
    }
}
