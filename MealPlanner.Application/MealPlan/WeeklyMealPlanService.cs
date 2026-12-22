using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.MealPlan;

public class WeeklyMealPlanService(MealPlannerDbContext context) : IWeeklyMealPlanService
{
    public async Task<WeeklyMealPlan> GetWeeklyMealPlanById(Guid id)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .FirstOrDefaultAsync(x => x.Id == id);

        return plan ?? throw new WeeklyMealPlanNotFoundException(id);
    }

    public async Task<WeeklyMealPlan?> GetWeeklyMealPlanByStartDate(DateOnly startDate)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .FirstOrDefaultAsync(x => x.WeekStartDate == startDate);

        return plan ?? throw new WeeklyMealPlanNotFoundException(startDate);
    }

    public async Task<WeeklyMealPlan> CreateWeeklyMealPlan(WeeklyMealPlan plan)
    {
        if (plan.WeekStartDate.DayOfWeek != DayOfWeek.Monday)
        {
            throw new InvalidWeekStartDateException(plan.WeekStartDate);
        }

        bool anyAsync = await context.WeeklyMealPlans.AnyAsync(x => x.WeekStartDate == plan.WeekStartDate);
        
        if (anyAsync)
        {
            throw new WeeklyMealPlanAlreadyExistsException(plan.WeekStartDate);
        }

        context.WeeklyMealPlans.Add(plan);
        await context.SaveChangesAsync();
        WeeklyMealPlan createdPlan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .SingleAsync(x => x.Id == plan.Id);

        return createdPlan;
    }

    public async Task<WeeklyMealPlan> UpdateWeeklyMealPlan(Guid id, WeeklyMealPlan request)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (plan is null)
        {
            throw new WeeklyMealPlanNotFoundException(id);
        }

        plan.WeekStartDate = request.WeekStartDate;
        plan.WeekEndDate = request.WeekStartDate.AddDays(6);

        context.MealPlanItems.RemoveRange(plan.Items);
        plan.Items.Clear();

        foreach (MealPlanItem item in request.Items)
        {
            plan.Items.Add(item);
        }

        await context.SaveChangesAsync();

        var updatedPlan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .SingleAsync(x => x.Id == id);

        return updatedPlan;
    }

    public async Task DeleteWeeklyMealPlan(Guid id)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .FirstOrDefaultAsync(x => x.Id == id);

        if (plan == null)
        {
            throw new WeeklyMealPlanNotFoundException(id);
        }

        context.WeeklyMealPlans.Remove(plan);
        await context.SaveChangesAsync();
    }
}