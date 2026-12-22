using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Application.MealPlan;

public interface IWeeklyMealPlanService
{
    Task<WeeklyMealPlan> GetWeeklyMealPlanById(Guid id);
    Task<WeeklyMealPlan> CreateWeeklyMealPlan(WeeklyMealPlan request);
    Task<WeeklyMealPlan> UpdateWeeklyMealPlan(Guid id, WeeklyMealPlan request);
    Task DeleteWeeklyMealPlan(Guid id);
    Task<WeeklyMealPlan?> GetWeeklyMealPlanByStartDate(DateOnly startDate);
}