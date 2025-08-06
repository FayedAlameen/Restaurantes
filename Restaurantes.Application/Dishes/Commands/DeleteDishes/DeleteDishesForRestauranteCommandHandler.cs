

using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Dishes.Commands.DeleteDishes;

public class DeleteDishesForRestauranteCommandHandler(ILogger<DeleteDishesForRestauranteCommandHandler> logger
    ,IRestaurantesRepository restaurantesRepository,
    IDishesRepository dishesRepository) 
    : IRequestHandler<DeleteDishesForRestauranteCommand>
{
    public async Task Handle(DeleteDishesForRestauranteCommand request, CancellationToken cancellationToken)
    {
        logger.LogWarning("Removing All Dishes From Restaurante {RestauranteId}", request.RestauranteId);
        
        var restaurante = await restaurantesRepository.GetByIdAsync(request.RestauranteId);
        if (restaurante == null) throw new NotFoundException(nameof(Restaurante), request.RestauranteId.ToString());
        
        await dishesRepository.Delete(restaurante.Dishes);
    }
}
