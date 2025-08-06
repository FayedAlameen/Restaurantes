

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Dishes.Commands.CreateDish;

public class CreateDishCommandHandler(ILogger<CreateDishCommandHandler> logger,
    IMapper mapper,
    IDishesRepository dishesRepository,
    IRestaurantesRepository restaurantesRepository) : IRequestHandler<CreateDishCommand, int>
{
    public async Task<int> Handle(CreateDishCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new Dish{@DishRequest}", request);
        var restaurante = await restaurantesRepository.GetByIdAsync(request.RestauranteID);
        if (restaurante == null) throw new NotFoundException(nameof(Restaurante), request.RestauranteID.ToString());

        var dish = mapper.Map<Dish>(request);
        return await dishesRepository.Create(dish);
    }
}
