

using MediatR;

namespace Restaurantes.Application.Dishes.Commands.DeleteDishes;

public class DeleteDishesForRestauranteCommand(int restauranteId) : IRequest
{
    public int RestauranteId { get; } = restauranteId;
}
