using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Application.MealPlan;

public interface IMonthlyMealPlanService
{
    Task<List<WeeklyMealPlan>> GetMonthlyMealPlan(int year, int month, CancellationToken cancellationToken);
}