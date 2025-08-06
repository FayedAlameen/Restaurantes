

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Restaurantes.Queries.GetAllRestaurantes;

public class GetAllRestaurantesQueriesHandler(ILogger<GetAllRestaurantesQueriesHandler> logger,
    IMapper mapper,
    IRestaurantesRepository restaurantesRepository) : IRequestHandler<GetAllRestaurantesQueries,
    IEnumerable<RestauranteDto>>
{
    public async Task<IEnumerable<RestauranteDto>> Handle(GetAllRestaurantesQueries request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all restaurantes");
        var restaurantes = await restaurantesRepository.GetAllAsync();
        var restaurantesDto = mapper.Map<IEnumerable<RestauranteDto>>(restaurantes);  
        return restaurantesDto!;
    }
}
