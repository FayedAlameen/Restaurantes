

using MediatR;
using Restaurantes.Application.Dishes.Dtos;

namespace Restaurantes.Application.Dishes.Queries.GetDishesForRestaurante;

public class GetDishesForRestauranteQuery(int restauranteId) : IRequest<IEnumerable<DishDto>>
{
    public int RestauranteId { get; } = restauranteId;
}
