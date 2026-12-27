using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PreparedMealsController(IPreparedMealsService preparedMealsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedPreparedMealResponse>> Get(
        [FromQuery] PaginatedPreparedMealRequest query,
        CancellationToken cancellationToken)
    {
        (List<PreparedMeal> preparedMeals, int totalCount) =
            await preparedMealsService.GetPaginatedPreparedMeals(query.ToPreparedMealQuery(), cancellationToken);
        return Ok(PreparedMealsMapper.ToPaginatedResponse(preparedMeals, query, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PreparedMealResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        PreparedMeal result = await preparedMealsService.GetPreparedMealById(id, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<PreparedMealResponse>> Post(
        [FromBody] PreparedMealRequest request,
        CancellationToken cancellationToken)
    {
        PreparedMeal result =
            await preparedMealsService.CreatePreparedMeal(request.ToEntity(), cancellationToken);
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<PreparedMealResponse>> Put(
        Guid id,
        [FromBody] PreparedMealRequest request,
        CancellationToken cancellationToken)
    {
        PreparedMeal result =
            await preparedMealsService.UpdatePreparedMeal(id, request.ToEntity(), cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await preparedMealsService.DeletePreparedMeal(id, cancellationToken);
        return NoContent();
    }
}
