

using MediatR;

namespace Restaurantes.Application.Restaurantes.Commands.DeleteRestaurante;

public class DeleteRestauranteCommand(int id) : IRequest
{
    public int Id { get; } = id;
}
