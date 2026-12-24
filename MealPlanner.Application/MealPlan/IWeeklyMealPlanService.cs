using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Application.MealPlan;

public interface IWeeklyMealPlanService
{
    Task<WeeklyMealPlan> GetWeeklyMealPlanById(Guid id, CancellationToken cancellationToken);
    Task<WeeklyMealPlan> CreateWeeklyMealPlan(WeeklyMealPlan request, CancellationToken cancellationToken);
    Task<WeeklyMealPlan> UpdateWeeklyMealPlan(Guid id, WeeklyMealPlan request, CancellationToken cancellationToken);
    Task DeleteWeeklyMealPlan(Guid id, CancellationToken cancellationToken);
    Task<WeeklyMealPlan> GetWeeklyMealPlanByStartDate(DateOnly startDate, CancellationToken cancellationToken);
}