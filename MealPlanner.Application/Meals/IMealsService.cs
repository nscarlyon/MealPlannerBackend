using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Application.Meals;

public interface IMealsService
{
    Task<Meal> GetMealById(Guid id, CancellationToken cancellationToken);
    Task<Meal> CreateMeal(Meal meal, CancellationToken cancellationToken);
    Task<Meal> UpdateMeal(Guid id, Meal meal, CancellationToken cancellationToken);
    Task<(List<Meal> Meals, int TotalCount)> GetPaginatedMeals(MealQuery query, CancellationToken cancellationToken);
    Task<Meal> DeleteMeal(Guid id, CancellationToken cancellationToken);
    Task CreateTestMeals(CancellationToken cancellationToken);
}