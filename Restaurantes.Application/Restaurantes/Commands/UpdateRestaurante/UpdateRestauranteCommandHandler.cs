
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;

namespace Restaurantes.Application.Restaurantes.Commands.UpdateRestaurante;

public class UpdateRestauranteCommandHandler(ILogger<UpdateRestauranteCommandHandler> logger,
    IRestaurantesRepository restaurantesRepository,
    IMapper mapper) : IRequestHandler<UpdateRestauranteCommand>
{
    public async Task Handle(UpdateRestauranteCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Updating restaurante with Id : {request.Id}");
        var restaurante = await restaurantesRepository.GetByIdAsync(request.Id);
        if (restaurante is null)
            throw new NotFoundException(nameof(Restaurante), request.Id.ToString());

        mapper.Map(request, restaurante);

        //restaurante.Name = request.Name;
        //restaurante.Description = request.Description;
        //restaurante.HasDelivery = request.HasDelivery;

        await restaurantesRepository.SaveChanges();
        
    }
}
