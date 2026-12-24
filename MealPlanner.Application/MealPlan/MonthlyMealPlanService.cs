using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.MealPlan;

public class MonthlyMealPlanService(MealPlannerDbContext context) : IMonthlyMealPlanService
{
    public async Task<List<WeeklyMealPlan>> GetMonthlyMealPlan(int year, int month, CancellationToken cancellationToken)
    {
        if (month is < 1 or > 12)
        {
            throw new ArgumentOutOfRangeException(nameof(month));
        }

        DateOnly monthStart = new(year, month, 1);
        DateOnly nextMonthStart = monthStart.AddMonths(1);

        List<WeeklyMealPlan> weeklyMealPlans = await context.WeeklyMealPlans
            .AsNoTracking()
            .Where(w => w.WeekStartDate < nextMonthStart
                        && w.WeekEndDate >= monthStart)
            .Include(w => w.Items)
            .ThenInclude(i => i.Meal)
            .Include(w => w.Items)
            .ThenInclude(i => i.Restaurant)
            .Include(w => w.Items)
            .ThenInclude(i => i.PreparedMeal)
            .OrderBy(w => w.WeekStartDate)
            .ToListAsync(cancellationToken);

        return weeklyMealPlans;
    }
}