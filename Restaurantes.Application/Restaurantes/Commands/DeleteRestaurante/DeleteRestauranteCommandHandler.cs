

using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Restaurantes.Commands.DeleteRestaurante;

public class DeleteRestauranteCommandHandler(ILogger<DeleteRestauranteCommandHandler> logger,
    IRestaurantesRepository restaurantesRepository) : IRequestHandler<DeleteRestauranteCommand>
{
    public async Task Handle(DeleteRestauranteCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Deleting restaurante by Id : {request.Id}");
        var restaurante = await restaurantesRepository.GetByIdAsync(request.Id);
        if (restaurante is null)
            throw new NotFoundException(nameof(Restaurante),request.Id.ToString());
        await restaurantesRepository.Delete(restaurante);
        
    }
}
