using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Entities.Restaurants;

namespace MealPlanner.Infrastructure.Entities.MealPlan;

public class MealPlanItem
{
    public Guid Id { get; set; }

    public DateOnly? Date { get; set; }

    public int SortOrder { get; set; }
    
    public required MealPlanItemType Type { get; set; }

    public required MealPlanItemStatus Status { get; set; }

    public Guid? MealId { get; set; }
    public Meal? Meal { get; set; }

    public Guid? RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }

    public Guid? PreparedMealId { get; set; }
    public PreparedMeal? PreparedMeal { get; set; }

    public Guid WeeklyMealPlanId { get; set; }
    public WeeklyMealPlan WeeklyMealPlan { get; set; } = null!;
}