

using Restaurantes.Domain.Entities;

namespace Restaurantes.Domain.Repositries;

public interface IDishesRepository
{
    Task<int> Create(Dish entity);
    Task Delete(IEnumerable<Dish> entities);
}
