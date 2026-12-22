using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Api.DTOs.Mappings;

public static class MonthlyMealPlanMapper
{
    public static MonthlyMealPlanResponse FromEntity(this List<WeeklyMealPlan> weeklyMealPlans)
    {
        return new MonthlyMealPlanResponse
        {
            WeeklyMealPlans = [.. weeklyMealPlans.Select(WeeklyMealPlanMapper.FromEntity)]
        };
    }
}