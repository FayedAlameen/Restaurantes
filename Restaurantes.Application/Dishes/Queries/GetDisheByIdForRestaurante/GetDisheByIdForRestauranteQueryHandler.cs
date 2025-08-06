

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Dishes.Dtos;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Dishes.Queries.GetDisheByIdForRestaurante;

public class GetDisheByIdForRestauranteQueryHandler(ILogger<GetDisheByIdForRestauranteQueryHandler> logger,
    IMapper mapper,
    IRestaurantesRepository restaurantesRepository
    ) : IRequestHandler<GetDisheByIdForRestauranteQuery, DishDto>
{
    public async Task<DishDto> Handle(GetDisheByIdForRestauranteQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving dish: {DishId}, for restaurante with Id: {RestauranteId}", 
            request.DishId,
            request.RestauranteId);
        var restaurante = await restaurantesRepository.GetByIdAsync(request.RestauranteId);
        if (restaurante == null) throw new NotFoundException(nameof(Restaurante), request.RestauranteId.ToString());
        var dish = restaurante.Dishes.FirstOrDefault(d => d.Id == request.DishId);
        if (dish == null) throw new NotFoundException(nameof(Dish), request.DishId.ToString());
        var result = mapper.Map<DishDto>(dish);
        return result;
    }
}
