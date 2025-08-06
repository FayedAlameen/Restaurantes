using Microsoft.Extensions.DependencyInjection;
using Restaurantes.Application.Restaurantes;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddApplication(this IServiceCollection services)
        {
            var applecationAssembly = typeof(ServiceCollectionExtensions).Assembly;
            services.AddScoped<IRestaurantesService,RestaurantesService>();
            //services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);
            services.AddAutoMapper(applecationAssembly);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applecationAssembly));
        }
    }
}