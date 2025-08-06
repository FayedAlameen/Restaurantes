using Microsoft.EntityFrameworkCore;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Repositries;
using Restaurantes.Infrastructure.Persistency;


namespace Restaurantes.Infrastructure.Repositries;

internal class RestaurantesRepository(RestaurantesDbContext dbContext) 
    : IRestaurantesRepository
{
    public async Task<int> Create(Restaurante entity)
    {
        dbContext.Restaurantes.Add(entity);
        await dbContext.SaveChangesAsync();
        return entity.Id;
    }

    public async Task Delete(Restaurante entity)
    {
        dbContext.Remove(entity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Restaurante>> GetAllAsync()
    {
        var restaurantes = await dbContext.Restaurantes.ToListAsync();
        return restaurantes;
    }

    public async Task<Restaurante?> GetByIdAsync(int Id)
    {
        var restaurante = await dbContext.Restaurantes
            .Include(r => r.Dishes)
            .FirstOrDefaultAsync(x => x.Id == Id);
        return restaurante;
    }

    public Task SaveChanges()
    => dbContext.SaveChangesAsync();
}
