

using AutoMapper;
using Restaurantes.Application.Dishes.Commands.CreateDish;
using Restaurantes.Domain.Entities;

namespace Restaurantes.Application.Dishes.Dtos;

public class DishesProfile : Profile
{
    public DishesProfile()
    {
        CreateMap<CreateDishCommand, Dish>();
        CreateMap<Dish,DishDto>();
    }
}
