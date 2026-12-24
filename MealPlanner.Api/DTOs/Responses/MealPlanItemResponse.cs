using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Api.DTOs.Responses;

public record MealPlanItemResponse
{
    public required Guid Id { get; init; }

    public DateOnly? Date { get; init; }

    public required int SortOrder { get; init; }

    public required MealPlanItemType Type { get; init; }

    public required MealPlanItemStatus Status { get; init; }

    public Guid? MealId { get; init; }

    public MealResponse? Meal { get; init; }

    public Guid? RestaurantId { get; init; }

    public RestaurantResponse? Restaurant { get; init; }

    public Guid? PreparedMealId { get; init; }

    public PreparedMealResponse? PreparedMeal { get; init; }
}