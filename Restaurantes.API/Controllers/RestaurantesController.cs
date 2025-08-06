using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update.Internal;
using Restaurantes.Application.Restaurantes;
using Restaurantes.Application.Restaurantes.Commands.CreateRestaurante;
using Restaurantes.Application.Restaurantes.Commands.DeleteRestaurante;
using Restaurantes.Application.Restaurantes.Commands.UpdateRestaurante;
using Restaurantes.Application.Restaurantes.Dtos;
using Restaurantes.Application.Restaurantes.Queries.GetAllRestaurantes;
using Restaurantes.Application.Restaurantes.Queries.GetRestauranteById;

namespace Restaurantes.API.Controllers;



[ApiController]
[Route("api/restaurantes")]
public class RestaurantesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var restaurates = await mediator.Send(new GetAllRestaurantesQueries());
        return Ok(restaurates);
    }
    [HttpGet("{Id}")]
    public async Task<IActionResult> GetById([FromRoute] int Id)
    {
        
            var restaurante = await mediator.Send(new GetRestauranteByIdQuerie(Id));
            return Ok(restaurante);
    }
    [HttpPost]
    public async Task<IActionResult> CreateRestaurante(CreateRestauranteCommand command)
    {
        int Id = await mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { Id }, null);
    }
    [HttpPatch("{Id}")]
    public async Task<IActionResult> UpdateRestaurante([FromRoute] int Id, UpdateRestauranteCommand command)
    {
        command.Id = Id;
        await mediator.Send(command);
        return NoContent();
        
    }
    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteRestaurante([FromRoute] int Id)
    {
        await mediator.Send(new DeleteRestauranteCommand(Id));
        return NoContent();
    }

}


//[ApiController]
//[Route("api/restaurantes")]
//public class RestaurantesController(IRestaurantesService restaurantesService) : ControllerBase
//{
//    [HttpGet]
//    public async Task<IActionResult> GetAll() 
//    {
//        var restaurates = await restaurantesService.GetAllRestaurantes();
//        return Ok(restaurates);
//    }
//    [HttpGet("{Id}")]
//    public async Task<IActionResult> GetById([FromRoute] int Id) 
//    {
//        var restaurante = await restaurantesService.GetById(Id);
//        if (restaurante == null)  
//            return NotFound(); 
//        return Ok(restaurante);
//    }
//    [HttpPost]
//    public async Task<IActionResult> CreateRestaurante(
//        [FromBody] CreateRestauranteDto createRestauranteDto) 
//    {
//        int Id = await restaurantesService.Create(createRestauranteDto);
//        return CreatedAtAction(nameof(GetById),new  {Id},null);
//    }
//}
