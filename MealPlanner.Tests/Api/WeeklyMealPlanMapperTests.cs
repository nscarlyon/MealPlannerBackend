using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Entities.Meals;

using Xunit;

namespace MealPlanner.Tests.Api;

public class WeeklyMealPlanMapperTests
{
    private static readonly Guid PlanId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e01");
    private static readonly Guid PancakesId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e02");
    private static readonly Guid CurryId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e03");
    private static readonly Guid LasagnaId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e04");

    // 2026-11-16 is a Monday.
    private static readonly DateOnly Monday = new(2026, 11, 16);

    [Fact]
    public void FromEntity_SortsItemsByDateThenSortOrder()
    {
        // Arrange
        WeeklyMealPlan plan = new()
        {
            Id = PlanId,
            WeekStartDate = Monday,
            WeekEndDate = Monday.AddDays(6),
            Items =
            [
                BuildItem(Monday.AddDays(1), 0, LasagnaId, "Lasagna"),
                BuildItem(Monday, 1, CurryId, "Curry"),
                BuildItem(Monday, 0, PancakesId, "Pancakes")
            ]
        };

        // Act
        WeeklyMealPlanResponse response = plan.FromEntity();

        // Assert
        Assert.Equal(PlanId, response.Id);
        Assert.Equal(Monday, response.WeekStartDate);
        Assert.Equal(Monday.AddDays(6), response.WeekEndDate);
        Assert.Equal([PancakesId, CurryId, LasagnaId], response.Items.Select(x => x.MealId));
        Assert.Equal(["Pancakes", "Curry", "Lasagna"], response.Items.Select(x => x.Meal.Name));
        Assert.Equal([Monday, Monday, Monday.AddDays(1)], response.Items.Select(x => x.Date));
        Assert.Equal([0, 1, 0], response.Items.Select(x => x.SortOrder));
    }

    [Fact]
    public void ToEntity_SetsWeekEndDateSixDaysAfterStart()
    {
        // Arrange
        WeeklyMealPlanRequest request = new() { WeekStartDate = Monday };

        // Act
        WeeklyMealPlan plan = request.ToEntity();

        // Assert
        Assert.Equal(Monday, plan.WeekStartDate);
        Assert.Equal(new DateOnly(2026, 11, 22), plan.WeekEndDate);
        Assert.Empty(plan.Items);
    }

    [Fact]
    public void ToEntity_MapsItems()
    {
        // Arrange
        WeeklyMealPlanRequest request = new()
        {
            WeekStartDate = Monday,
            Items = [new MealPlanItemRequest { Date = Monday.AddDays(2), SortOrder = 1, MealId = CurryId }]
        };

        // Act
        WeeklyMealPlan plan = request.ToEntity();

        // Assert
        MealPlanItem item = Assert.Single(plan.Items);
        Assert.Equal(Monday.AddDays(2), item.Date);
        Assert.Equal(1, item.SortOrder);
        Assert.Equal(CurryId, item.MealId);
    }

    private static MealPlanItem BuildItem(DateOnly date, int sortOrder, Guid mealId, string mealName)
    {
        return new MealPlanItem
        {
            Date = date,
            SortOrder = sortOrder,
            MealId = mealId,
            Meal = new Meal { Id = mealId, Name = mealName }
        };
    }
}
