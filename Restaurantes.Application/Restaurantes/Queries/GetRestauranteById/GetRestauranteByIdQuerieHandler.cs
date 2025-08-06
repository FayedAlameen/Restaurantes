

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Restaurantes.Queries.GetRestauranteById;

public class GetRestauranteByIdQuerieHandler(ILogger<GetRestauranteByIdQuerieHandler> logger,
    IRestaurantesRepository restaurantesRepository,
    IMapper mapper) 
    : IRequestHandler<GetRestauranteByIdQuerie, RestauranteDto>
{
    public async Task<RestauranteDto> Handle(GetRestauranteByIdQuerie request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Getting restaurante {request.Id}");
        var restaurante = await restaurantesRepository.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Restaurante), request.Id.ToString());
        var restauranteDto = mapper.Map<RestauranteDto>(restaurante); 
        return restauranteDto;
    }
}
