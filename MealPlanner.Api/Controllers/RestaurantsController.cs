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
    public async Task<ActionResult<PaginatedRestaurantResponse>> Get(
        [FromQuery] PaginatedRestaurantRequest query,
        CancellationToken cancellationToken)
    {
        (List<Restaurant> restaurants, int totalCount) =
            await restaurantsService.GetPaginatedRestaurants(query.ToRestaurantQuery(), cancellationToken);
        return Ok(RestaurantsMapper.ToPaginatedResponse(restaurants, query, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RestaurantResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        Restaurant result = await restaurantsService.GetRestaurantById(id, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<RestaurantResponse>> Post(
        [FromBody] RestaurantRequest request,
        CancellationToken cancellationToken)
    {
        Restaurant result = await restaurantsService.CreateRestaurant(request.ToEntity(), cancellationToken);
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<RestaurantResponse>> Put(
        Guid id,
        [FromBody] RestaurantRequest request,
        CancellationToken cancellationToken)
    {
        Restaurant result = await restaurantsService.UpdateRestaurant(id, request.ToEntity(), cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await restaurantsService.DeleteRestaurant(id, cancellationToken);
        return NoContent();
    }
}
