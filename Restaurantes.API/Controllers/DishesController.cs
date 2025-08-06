using MediatR;
using Microsoft.AspNetCore.Mvc;
using Restaurantes.Application.Dishes.Commands.CreateDish;
using Restaurantes.Application.Dishes.Commands.DeleteDishes;
using Restaurantes.Application.Dishes.Dtos;
using Restaurantes.Application.Dishes.Queries.GetDisheByIdForRestaurante;
using Restaurantes.Application.Dishes.Queries.GetDishesForRestaurante;

namespace Restaurantes.API.Controllers;

[Route("api/restaurantes/{restauranteId}/dishes")]
[ApiController]
public class DishesController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateDish([FromRoute] int restauranteId, CreateDishCommand command)
    {
        command.RestauranteID = restauranteId;
        var dishId = await mediator.Send(command);
        return CreatedAtAction(nameof(GetByIdForRestaurante), new { restauranteId,dishId }, null);
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DishDto>>> GetAllForRestaurante([FromRoute] int restauranteId) 
    {
        var dishes = await mediator.Send(new GetDishesForRestauranteQuery(restauranteId));
        return Ok(dishes);
    }
    [HttpGet("{dishId}")]
    public async Task<ActionResult<DishDto>> GetByIdForRestaurante([FromRoute] int restauranteId,
        [FromRoute] int dishId)
    {
        var dish = await mediator.Send(new GetDisheByIdForRestauranteQuery(restauranteId, dishId));
        return Ok(dish);
    }
    [HttpDelete]
    public async Task<IActionResult> DeleteDishesForRestaurante([FromRoute] int restauranteId) 
    {
        await mediator.Send(new DeleteDishesForRestauranteCommand(restauranteId));
        return NoContent();
    }
}
