using MediatR;

namespace Restaurantes.Application.Dishes.Commands.CreateDish;

public class CreateDishCommand : IRequest<int>
{
    //public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }

    public int? KiloCalories { get; set; }
    public int RestauranteID { get; set; }
}
