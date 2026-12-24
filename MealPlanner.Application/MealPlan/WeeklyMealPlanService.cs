using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.MealPlan;

public class WeeklyMealPlanService(MealPlannerDbContext context) : IWeeklyMealPlanService
{
    public async Task<WeeklyMealPlan> GetWeeklyMealPlanById(Guid id, CancellationToken cancellationToken)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .Include(x => x.Items)
            .ThenInclude(x => x.Restaurant)
            .Include(x => x.Items)
            .ThenInclude(x => x.PreparedMeal)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return plan ?? throw new WeeklyMealPlanNotFoundException(id);
    }

    public async Task<WeeklyMealPlan> GetWeeklyMealPlanByStartDate(
        DateOnly startDate,
        CancellationToken cancellationToken)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .AsNoTracking()
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .Include(x => x.Items)
            .ThenInclude(x => x.Restaurant)
            .Include(x => x.Items)
            .ThenInclude(x => x.PreparedMeal)
            .FirstOrDefaultAsync(x => x.WeekStartDate == startDate, cancellationToken);

        return plan ?? throw new WeeklyMealPlanNotFoundException(startDate);
    }

    public async Task<WeeklyMealPlan> CreateWeeklyMealPlan(WeeklyMealPlan plan, CancellationToken cancellationToken)
    {
        if (plan.WeekStartDate.DayOfWeek != DayOfWeek.Monday)
        {
            throw new InvalidWeekStartDateException(plan.WeekStartDate);
        }

        ValidateItems(plan.Items);

        bool anyAsync =
            await context.WeeklyMealPlans.AnyAsync(x => x.WeekStartDate == plan.WeekStartDate, cancellationToken);
        
        if (anyAsync)
        {
            throw new WeeklyMealPlanAlreadyExistsException(plan.WeekStartDate);
        }

        context.WeeklyMealPlans.Add(plan);
        await context.SaveChangesAsync(cancellationToken);
        WeeklyMealPlan createdPlan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .Include(x => x.Items)
            .ThenInclude(x => x.Restaurant)
            .Include(x => x.Items)
            .ThenInclude(x => x.PreparedMeal)
            .SingleAsync(x => x.Id == plan.Id, cancellationToken);

        return createdPlan;
    }

    public async Task<WeeklyMealPlan> UpdateWeeklyMealPlan(
        Guid id,
        WeeklyMealPlan request,
        CancellationToken cancellationToken)
    {
        ValidateItems(request.Items);

        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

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

        await context.SaveChangesAsync(cancellationToken);

        var updatedPlan = await context.WeeklyMealPlans
            .Include(x => x.Items)
            .ThenInclude(x => x.Meal)
            .Include(x => x.Items)
            .ThenInclude(x => x.Restaurant)
            .Include(x => x.Items)
            .ThenInclude(x => x.PreparedMeal)
            .SingleAsync(x => x.Id == id, cancellationToken);

        return updatedPlan;
    }

    public async Task DeleteWeeklyMealPlan(Guid id, CancellationToken cancellationToken)
    {
        WeeklyMealPlan? plan = await context.WeeklyMealPlans
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (plan == null)
        {
            throw new WeeklyMealPlanNotFoundException(id);
        }

        context.WeeklyMealPlans.Remove(plan);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    ///     Every item needs exactly one source (meal, restaurant or prepared meal). Leftovers, Freezer and Custom
    ///     items can use any source; the other types must use the source they are named after.
    /// </summary>
    private static void ValidateItems(IEnumerable<MealPlanItem> items)
    {
        foreach (MealPlanItem item in items)
        {
            Guid?[] sources = [item.MealId, item.RestaurantId, item.PreparedMealId];

            if (sources.Count(x => x is not null) != 1)
            {
                throw new InvalidMealPlanItemException(
                    $"A '{item.Type}' item must have exactly one of meal, restaurant or prepared meal.");
            }

            bool sourceMatchesType = item.Type switch
            {
                MealPlanItemType.Meal => item.MealId is not null,
                MealPlanItemType.Restaurant => item.RestaurantId is not null,
                MealPlanItemType.PreparedMeal => item.PreparedMealId is not null,

                MealPlanItemType.Leftovers or
                MealPlanItemType.Freezer or
                MealPlanItemType.Custom => true,

                _ => false
            };

            if (!sourceMatchesType)
            {
                throw new InvalidMealPlanItemException(
                    $"A '{item.Type}' item must reference a source of the same type.");
            }
        }
    }
}