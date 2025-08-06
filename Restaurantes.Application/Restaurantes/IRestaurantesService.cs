using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Domain.Entities;

namespace Restaurantes.Application.Restaurantes
{
    public interface IRestaurantesService //no need any more we got queries + commands
    {
        Task<IEnumerable<RestauranteDto>> GetAllRestaurantes();
        Task<RestauranteDto?>GetById(int id);
        Task<int> Create(CreateRestauranteDto createRestauranteDto);
    }
}