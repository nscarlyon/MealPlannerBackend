using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Api.DTOs.Mappings;

public static class PreparedMealsMapper
{
    public static PreparedMealResponse FromEntity(this PreparedMeal preparedMeal)
    {
        return new PreparedMealResponse
        {
            Id = preparedMeal.Id,
            Name = preparedMeal.Name,
            VendorId = preparedMeal.VendorId,
            Description = preparedMeal.Description,
            Cuisine = preparedMeal.Cuisine
        };
    }
}
