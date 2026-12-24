using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MonthlyMealPlanController(IMonthlyMealPlanService monthlyMealPlanService) : ControllerBase
{
    [HttpGet("{request}")]
    public async Task<ActionResult<MonthlyMealPlanResponse>> Get(DateOnly request, CancellationToken cancellationToken)
    {
        var result = await monthlyMealPlanService.GetMonthlyMealPlan(request.Year, request.Month, cancellationToken);
        return Ok(result.FromEntity());
    }
}