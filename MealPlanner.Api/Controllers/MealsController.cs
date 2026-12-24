using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.Meals;
using MealPlanner.Infrastructure.Entities.Meals;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MealsController(IMealsService mealsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedMealResponse>> Get(
        [FromQuery] PaginatedMealRequest query,
        CancellationToken cancellationToken)
    {
        (List<Meal> meals, int totalCount) =
            await mealsService.GetPaginatedMeals(query.ToMealQuery(), cancellationToken);
        return Ok(MealsMapper.ToPaginatedResponse(meals, query, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MealResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        Meal result = await mealsService.GetMealById(id, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<MealResponse>> Post(
        [FromBody] MealRequest request,
        CancellationToken cancellationToken)
    {
        Meal result = await mealsService.CreateMeal(request.ToEntity(), cancellationToken);
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MealResponse>> Put(
        Guid id,
        [FromBody] MealRequest request,
        CancellationToken cancellationToken)
    {
        Meal result = await mealsService.UpdateMeal(id, request.ToEntity(), cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<MealResponse>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await mealsService.DeleteMeal(id, cancellationToken);
        return NoContent();
    }

    // For Testing
    [HttpPost("test")]
    public async Task<ActionResult> PostTest(CancellationToken cancellationToken)
    {
        await mealsService.CreateTestMeals(cancellationToken);
        return NoContent();
    }
}