using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WeeklyMealPlanController(IWeeklyMealPlanService weeklyMealPlanService) : ControllerBase
{
    [HttpGet("{startDate}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Get(DateOnly startDate, CancellationToken cancellationToken)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.GetWeeklyMealPlanByStartDate(startDate, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.GetWeeklyMealPlanById(id, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Post(
        [FromBody] WeeklyMealPlanRequest request,
        CancellationToken cancellationToken)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.CreateWeeklyMealPlan(request.ToEntity(), cancellationToken);
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Put(
        Guid id,
        [FromBody] WeeklyMealPlanRequest request,
        CancellationToken cancellationToken)
    {
        WeeklyMealPlan result =
            await weeklyMealPlanService.UpdateWeeklyMealPlan(id, request.ToEntity(), cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await weeklyMealPlanService.DeleteWeeklyMealPlan(id, cancellationToken);
        return NoContent();
    }
}