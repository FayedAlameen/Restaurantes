using AutoMapper;
using Microsoft.Extensions.Logging;
using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Domain.Entities;
using Restaurantes.Domain.Repositries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurantes.Application.Restaurantes
{
    internal class RestaurantesService(IRestaurantesRepository restaurantesRepository,
        ILogger<RestaurantesService> logger,
        IMapper mapper) : IRestaurantesService
    {   //no need any more we got queries + commands
        public async Task<int> Create(CreateRestauranteDto createRestauranteDto)
        {
            // no need any more cos we got command and handler
            logger.LogInformation("Create restaurante");
            var restaurante = mapper.Map<Restaurante>(createRestauranteDto);
            int Id = await restaurantesRepository.Create(restaurante);
            return Id;
        }

        public async Task<IEnumerable<RestauranteDto>> GetAllRestaurantes()
        {
            logger.LogInformation("Getting all restaurantes");
            var restaurantes = await restaurantesRepository.GetAllAsync();
            var restaurantesDto = mapper.Map<IEnumerable<RestauranteDto>>(restaurantes); //restaurantes.Select(RestauranteDto.FromEntity); 
            return restaurantesDto!;
        }

        public async Task<RestauranteDto?> GetById(int Id)
        {
            logger.LogInformation($"Getting restaurante {Id}");
            var restaurante = await restaurantesRepository.GetByIdAsync(Id);
            var restauranteDto = mapper.Map<RestauranteDto?>(restaurante); //RestauranteDto.FromEntity(restaurante);
            return restauranteDto;
        }
    }
}
