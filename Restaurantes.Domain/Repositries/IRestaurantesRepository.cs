

using Restaurantes.Domain.Entities;

namespace Restaurantes.Domain.Repositries;

public interface IRestaurantesRepository
{
    Task<IEnumerable<Restaurante>> GetAllAsync();
    Task<Restaurante?> GetByIdAsync(int id);
    Task<int> Create(Restaurante entity);
    Task Delete(Restaurante entity);
    Task SaveChanges();

}
