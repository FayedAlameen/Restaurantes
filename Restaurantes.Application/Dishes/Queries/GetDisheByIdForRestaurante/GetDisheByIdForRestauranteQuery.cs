using MediatR;
using Restaurantes.Application.Dishes.Dtos;


namespace Restaurantes.Application.Dishes.Queries.GetDisheByIdForRestaurante;

public class GetDisheByIdForRestauranteQuery(int restauranteId,int dishId) : IRequest<DishDto>
{
    public int RestauranteId { get; } = restauranteId;
    public int DishId { get; } = dishId;
}
