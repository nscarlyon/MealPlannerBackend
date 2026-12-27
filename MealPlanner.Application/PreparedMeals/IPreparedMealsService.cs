using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Application.PreparedMeals;

public interface IPreparedMealsService
{
    Task<PreparedMeal> GetPreparedMealById(Guid id, CancellationToken cancellationToken);
    Task<(List<PreparedMeal> PreparedMeals, int TotalCount)> GetPaginatedPreparedMeals(
        PreparedMealQuery query,
        CancellationToken cancellationToken);
    Task<PreparedMeal> UpdatePreparedMeal(Guid id, PreparedMeal request, CancellationToken cancellationToken);
    Task DeletePreparedMeal(Guid id, CancellationToken cancellationToken);
    Task<PreparedMeal> CreatePreparedMeal(PreparedMeal preparedMeal, CancellationToken cancellationToken);
}
