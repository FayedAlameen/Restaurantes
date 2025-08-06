

using MediatR;
using Restaurantes.Application.Restaurantes.Dtos;

namespace Restaurantes.Application.Restaurantes.Queries.GetRestauranteById;

public class GetRestauranteByIdQuerie(int id) : IRequest<RestauranteDto>
{
    public int Id { get; } = id;
}
