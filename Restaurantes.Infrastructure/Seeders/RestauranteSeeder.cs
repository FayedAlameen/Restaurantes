using Restaurantes.Domain.Entities;
using Restaurantes.Infrastructure.Persistency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurantes.Infrastructure.Seeders;

internal class RestauranteSeeder(RestaurantesDbContext dbContext) : IRestauranteSeeder
{
    public async Task Seed()
    {
        if (await dbContext.Database.CanConnectAsync())
        {
            if (!dbContext.Restaurantes.Any())
            {
                var restaurantes = GetRestaurantes();
                dbContext.Restaurantes.AddRange(restaurantes);
                await dbContext.SaveChangesAsync();
            }
        }
    }

    private IEnumerable<Restaurante> GetRestaurantes()
    {
        List<Restaurante> restaurantes = [
            new()
            {
                Name = "FASTF",
                Category = "FastFood",
                Description = "Fastf fast food yam yam :p",
                ContactEmail = "Potatalolo20@gmail.com",
                ContactNumber = "0944522113",
                HasDelivery = true,
                Dishes = [
                    new()
                    {
                        Name = "yam yam boom",
                        Description = "Hot food get ready for the boom",
                        Price = 12.500m,
                    },
                    new()
                    {
                        Name = "yam yam pizza",
                        Description = "Lazy food ger eade for cheess boom",
                        Price = 12.500m,
                    }
                    ],
                address = new()
                {
                    City = "Meaaw City",
                    Street = "Meaaw Street",
                    PostalCode = "Meaaw 108WM"
                }
            },
            new Restaurante()
            {
                Name = "Rabet Fit",
                Category = "FastFood",
                Description = "Rabit fast food :)",
                ContactEmail = "Potatalolo20@gmail.com",
                ContactNumber = "0900000013",
                HasDelivery = true,
                Dishes = [
                    new()
                    {
                        Name = "Berger boom",
                        Description = "Testy food boom",
                        Price = 17.500m,
                    },
                    new()
                    {
                        Name = "pizza yam pro",
                        Description = "Lazy food ger eade for cheess pro",
                        Price = 12.500m,
                    }
                    ],
                address = new()
                {
                    City = "Meaaw City",
                    Street = "Meaaw Street 2",
                    PostalCode = "Meaaw 112WM"
                }
            }
        ];
        return restaurantes;
    }
}
