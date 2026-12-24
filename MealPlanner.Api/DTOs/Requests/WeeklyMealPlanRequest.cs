using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Api.DTOs.Requests;

public record WeeklyMealPlanRequest
{
    public Guid Id { get; init; }

    [MustBeMonday] public required DateOnly WeekStartDate { get; init; }

    public List<MealPlanItemRequest> Items { get; init; } = [];
}

public record MealPlanItemRequest
{
    public Guid Id { get; init; }

    public DateOnly? Date { get; init; }

    public required int SortOrder { get; init; }

    public MealPlanItemType Type { get; init; }

    public MealPlanItemStatus Status { get; init; }

    public Guid? MealId { get; init; }

    public Guid? RestaurantId { get; init; }

    public Guid? PreparedMealId { get; init; }
}