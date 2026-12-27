using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;
using MealPlanner.Infrastructure.Entities.MealPlan;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Entities.Restaurants;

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
        Assert.Equal(["Pancakes", "Curry", "Lasagna"], response.Items.Select(x => x.Meal?.Name));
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

    [Fact]
    public void ToEntity_MapsRestaurantAndPreparedMealItems()
    {
        // Arrange
        Guid restaurantId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e05");
        Guid preparedMealId = new("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e06");
        WeeklyMealPlanRequest request = new()
        {
            WeekStartDate = Monday,
            Items =
            [
                new MealPlanItemRequest
                {
                    SortOrder = 0,
                    Type = MealPlanItemType.Restaurant,
                    Status = MealPlanItemStatus.Done,
                    RestaurantId = restaurantId
                },
                new MealPlanItemRequest
                {
                    SortOrder = 1, Type = MealPlanItemType.Freezer, PreparedMealId = preparedMealId
                }
            ]
        };

        // Act
        WeeklyMealPlan plan = request.ToEntity();

        // Assert
        Assert.Collection(
            plan.Items.OrderBy(x => x.SortOrder),
            x =>
            {
                Assert.Null(x.Date);
                Assert.Equal(MealPlanItemType.Restaurant, x.Type);
                Assert.Equal(MealPlanItemStatus.Done, x.Status);
                Assert.Equal(restaurantId, x.RestaurantId);
                Assert.Null(x.MealId);
            },
            x =>
            {
                Assert.Equal(MealPlanItemType.Freezer, x.Type);
                Assert.Equal(MealPlanItemStatus.Planned, x.Status);
                Assert.Equal(preparedMealId, x.PreparedMealId);
            });
    }

    [Fact]
    public void FromEntity_MapsRestaurantAndPreparedMeal()
    {
        // Arrange
        Vendor vendor = new() { Id = new Guid("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e07"), Name = "Fresh Foods" };
        Restaurant restaurant = new() { Id = new Guid("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e05"), Name = "Thai Garden" };
        PreparedMeal preparedMeal = new()
        {
            Id = new Guid("9d2e4f60-1a3b-4c5d-8e7f-0a1b2c3d4e06"),
            Name = "Chicken Bowl",
            VendorId = vendor.Id,
            Vendor = vendor
        };
        WeeklyMealPlan plan = new()
        {
            WeekStartDate = Monday,
            Items =
            [
                new MealPlanItem
                {
                    SortOrder = 0,
                    Type = MealPlanItemType.Restaurant,
                    Status = MealPlanItemStatus.Skipped,
                    RestaurantId = restaurant.Id,
                    Restaurant = restaurant
                },
                new MealPlanItem
                {
                    SortOrder = 1,
                    Type = MealPlanItemType.PreparedMeal,
                    PreparedMealId = preparedMeal.Id,
                    PreparedMeal = preparedMeal,
                    Status = MealPlanItemStatus.Planned
                }
            ]
        };

        // Act
        WeeklyMealPlanResponse response = plan.FromEntity();

        // Assert
        Assert.Equal(MealPlanItemType.Restaurant, response.Items[0].Type);
        Assert.Equal(MealPlanItemStatus.Skipped, response.Items[0].Status);
        Assert.Equal(restaurant.Id, response.Items[0].RestaurantId);
        Assert.Equal("Thai Garden", response.Items[0].Restaurant?.Name);
        Assert.Null(response.Items[0].Meal);
        Assert.Equal(preparedMeal.Id, response.Items[1].PreparedMealId);
        Assert.Equal("Chicken Bowl", response.Items[1].PreparedMeal?.Name);
        Assert.Equal(vendor.Id, response.Items[1].PreparedMeal?.VendorId);
    }

    private static MealPlanItem BuildItem(DateOnly date, int sortOrder, Guid mealId, string mealName)
    {
        return new MealPlanItem
        {
            Date = date,
            SortOrder = sortOrder,
            Type = MealPlanItemType.Meal,
            MealId = mealId,
            Meal = new Meal
            {
                Id = mealId,
                Name = mealName
            },
            Status = MealPlanItemStatus.Planned
        };
    }
}
