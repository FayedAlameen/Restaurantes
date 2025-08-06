

using MediatR;
using Restaurantes.Domain.Entities;

namespace Restaurantes.Application.Restaurantes.Commands.UpdateRestaurante;

public class UpdateRestauranteCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public bool HasDelivery { get; set; }
    
}
