using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Application.Meals;

public interface IMealsService
{
    Task<Meal> GetMealById(Guid id);
    Task<Meal> CreateMeal(Meal meal);
    Task<Meal> UpdateMeal(Guid id, Meal meal);
    Task<(List<Meal> Meals, int TotalCount)> GetPaginatedMeals(MealQuery query);
    Task<Meal> DeleteMeal(Guid id);
    Task CreateTestMeals();
}