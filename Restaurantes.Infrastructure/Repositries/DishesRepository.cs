using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Repositries;
using Restaurantes.Infrastructure.Persistency;

namespace Restaurantes.Infrastructure.Repositries;

internal class DishesRepository(RestaurantesDbContext dbContext) 
    : IDishesRepository
{
    public async Task<int> Create(Dish entity)
    {
        dbContext.dishes.Add(entity);
        await dbContext.SaveChangesAsync();
        return entity.Id;
    }

    public async Task Delete(IEnumerable<Dish> entities)
    {
        dbContext.dishes.RemoveRange(entities);
        await dbContext.SaveChangesAsync();
    }
}
