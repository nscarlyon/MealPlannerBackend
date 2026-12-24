using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.MealPlan;
using MealPlanner.Application.Meals;
using MealPlanner.Infrastructure.Entities.MealPlan;

namespace MealPlanner.Api.DTOs.Mappings;

public static class WeeklyMealPlanMapper
{
    public static WeeklyMealPlanResponse FromEntity(this WeeklyMealPlan plan)
    {
        return new WeeklyMealPlanResponse
        {
            Id = plan.Id,
            WeekStartDate = plan.WeekStartDate,
            WeekEndDate = plan.WeekEndDate,
            Items =
            [
                .. plan.Items
                    .OrderBy(x => x.Date)
                    .ThenBy(x => x.SortOrder)
                    .Select(FromEntity)
            ]
        };
    }

    private static MealPlanItemResponse FromEntity(this MealPlanItem item)
    {
        return new MealPlanItemResponse
        {
            Id = item.Id,
            Date = item.Date,
            SortOrder = item.SortOrder,
            Type = item.Type,
            Status = item.Status,
            MealId = item.MealId,
            Meal = item.Meal?.FromEntity(),
            RestaurantId = item.RestaurantId,
            Restaurant = item.Restaurant?.FromEntity(),
            PreparedMealId = item.PreparedMealId,
            PreparedMeal = item.PreparedMeal?.FromEntity()
        };
    }

    public static WeeklyMealPlan ToEntity(this WeeklyMealPlanRequest request)
    {
        WeeklyMealPlan plan = new()
        {
            WeekStartDate = request.WeekStartDate, 
            WeekEndDate = request.WeekStartDate.AddDays(6), Items = []
        };

        if (request.Items.Count == 0)
        {
            return plan;
        }

        foreach (MealPlanItemRequest itemReq in request.Items)
        {
            plan.Items.Add(new MealPlanItem
            {
                Date = itemReq.Date,
                SortOrder = itemReq.SortOrder,
                Type = itemReq.Type,
                Status = itemReq.Status,
                MealId = itemReq.MealId,
                RestaurantId = itemReq.RestaurantId,
                PreparedMealId = itemReq.PreparedMealId
            });
        }

        return plan;
    }
}