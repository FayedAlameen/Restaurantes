using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Dishes.Dtos;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Exceptions;
using Restaurantes.Domain.Repositries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurantes.Application.Dishes.Queries.GetDishesForRestaurante
{
    public class GetDishesForRestauranteQueryHandler(ILogger<GetDishesForRestauranteQueryHandler> logger,
        IRestaurantesRepository restaurantesRepository,
        IMapper mapper)
        : IRequestHandler<GetDishesForRestauranteQuery, IEnumerable<DishDto>>
    {
        public async Task<IEnumerable<DishDto>> Handle(GetDishesForRestauranteQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Retrieving dishes for restaurante with Id: {RestauranteId}", request.RestauranteId);
            var restaurante = await restaurantesRepository.GetByIdAsync(request.RestauranteId);
            if (restaurante == null) throw new NotFoundException(nameof(Restaurante), request.RestauranteId.ToString());
            var result = mapper.Map<IEnumerable<DishDto>>(restaurante.Dishes);
            return result;
        }
    }
}
