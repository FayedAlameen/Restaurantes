

using MediatR;
using Restaurantes.Application.Restaurantes.Dtos;

namespace Restaurantes.Application.Restaurantes.Queries.GetAllRestaurantes;

public class GetAllRestaurantesQueries : IRequest<IEnumerable<RestauranteDto>>
{

}
