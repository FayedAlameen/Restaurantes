
using AutoMapper;
using Restaurantes.Application.Restaurantes.Commands.CreateRestaurante;
using Restaurantes.Application.Restaurantes.Commands.UpdateRestaurante;
using Restaurantes.Domain.Entities;

namespace Restaurantes.Application.Restaurantes.Dtos;

public class RestaurantesProfile : Profile
{
    public RestaurantesProfile()
    {
        CreateMap<UpdateRestauranteCommand, Restaurante>();
        CreateMap<CreateRestauranteCommand, Restaurante>()
            .ForMember(d => d.address, opt => opt.MapFrom(
                src => new Address 
                {
                    City = src.City,
                    PostalCode = src.PostalCode,
                    Street = src.Street
                }));

        CreateMap<Restaurante, RestauranteDto>()
            .ForMember(d => d.City, opt => 
                opt.MapFrom(src => src.address == null ? null : src.address.City))
            .ForMember(d => d.PostalCode, opt =>
                opt.MapFrom(src => src.address == null ? null : src.address.PostalCode))
            .ForMember(d => d.Street, opt =>
                opt.MapFrom(src => src.address == null ? null : src.address.Street))
            .ForMember(d => d.Dishes, opt => opt.MapFrom(src => src.Dishes));
    }
}
