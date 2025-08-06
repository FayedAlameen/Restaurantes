

using Restaurantes.Application.Dishes.Dtos;
using Restaurantes.Domain.Entities;

namespace Restaurantes.Application.Restaurantes.Dtos;

public class RestauranteDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public bool HasDelivery { get; set; }
    public string? City { get; set; }
    public string? Street { get; set; }
    public string? PostalCode { get; set; }
    public List<DishDto> Dishes { get; set; } = [];

    public static RestauranteDto? FromEntity(Restaurante? restaurante) 
    {
        if (restaurante == null) return null;
        return new RestauranteDto()
        {
            Category = restaurante.Category,
            Description = restaurante.Description,
            Id = restaurante.Id,
            HasDelivery = restaurante.HasDelivery,
            Name = restaurante.Name,
            City = restaurante.address?.City,
            Street = restaurante.address?.Street,
            PostalCode = restaurante.address?.PostalCode,
            Dishes = restaurante.Dishes.Select(DishDto.FromEntity).ToList()
        };
    }
}
