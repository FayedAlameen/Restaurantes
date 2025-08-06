

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Restaurantes.Commands.CreateRestaurante;

public class CreateRestauranteCommandHandler(ILogger<CreateRestauranteCommandHandler> logger,
    IMapper mapper,
    IRestaurantesRepository restaurantesRepository) : IRequestHandler<CreateRestauranteCommand, int>
{
    public async Task<int> Handle(CreateRestauranteCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Create restaurante {@Restaurante}", request);
        var restaurante = mapper.Map<Restaurante>(request);
        int Id = await restaurantesRepository.Create(restaurante);
        return Id;
    }
}
