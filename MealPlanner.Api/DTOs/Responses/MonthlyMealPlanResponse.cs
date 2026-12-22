
namespace MealPlanner.Api.DTOs.Responses;

public record MonthlyMealPlanResponse
{
    public List<WeeklyMealPlanResponse> WeeklyMealPlans { get; set; } = [];
}