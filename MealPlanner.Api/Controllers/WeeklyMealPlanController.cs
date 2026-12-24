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
    public async Task<ActionResult<WeeklyMealPlanResponse>> Get(DateOnly startDate)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.GetWeeklyMealPlanByStartDate(startDate);
        return Ok(result.FromEntity());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Get(Guid id)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.GetWeeklyMealPlanById(id);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Post([FromBody] WeeklyMealPlanRequest request)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.CreateWeeklyMealPlan(request.ToEntity());
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Put(Guid id, [FromBody] WeeklyMealPlanRequest request)
    {
        WeeklyMealPlan result = await weeklyMealPlanService.UpdateWeeklyMealPlan(id, request.ToEntity());
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<WeeklyMealPlanResponse>> Delete(Guid id)
    {
        await weeklyMealPlanService.DeleteWeeklyMealPlan(id);
        return NoContent();
    }
}