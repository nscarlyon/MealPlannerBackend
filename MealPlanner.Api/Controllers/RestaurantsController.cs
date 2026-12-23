using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.Restaurants;
using MealPlanner.Infrastructure.Entities.Restaurants;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RestaurantsController(IRestaurantsService restaurantsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedRestaurantResponse>> Get([FromQuery] PaginatedRestaurantRequest query)
    {
        (List<Restaurant> restaurants, int totalCount) =
            await restaurantsService.GetPaginatedRestaurants(query.ToRestaurantQuery());
        return Ok(RestaurantsMapper.ToPaginatedResponse(restaurants, query, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RestaurantResponse>> Get(Guid id)
    {
        Restaurant result = await restaurantsService.GetRestaurantById(id);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<RestaurantResponse>> Post([FromBody] RestaurantRequest request)
    {
        Restaurant result = await restaurantsService.CreateRestaurant(request.ToEntity());
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RestaurantResponse>> Put(Guid id, [FromBody] RestaurantRequest request)
    {
        Restaurant result = await restaurantsService.UpdateRestaurant(id, request.ToEntity());
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await restaurantsService.DeleteRestaurant(id);
        return NoContent();
    }
}
