using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.Meals;

public class MealsService(MealPlannerDbContext context) : IMealsService
{
    public async Task<Meal> GetMealById(Guid id, CancellationToken cancellationToken)
    {
        Meal? meal = await context.Meals
            .Include(m => m.Ingredients)
            .ThenInclude(mi => mi.Ingredient)
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

        return meal ?? throw new MealNotFoundException(id);
    }

    public async Task<Meal> CreateMeal(Meal meal, CancellationToken cancellationToken)
    {
        List<MealIngredient> requestedIngredients = [.. meal.Ingredients];
        meal.Ingredients.Clear();

        await AddIngredientsToMeal(requestedIngredients, meal, cancellationToken);

        context.Meals.Add(meal);
        await context.SaveChangesAsync(cancellationToken);

        return meal;
    }

    public async Task<Meal> UpdateMeal(Guid id, Meal request, CancellationToken cancellationToken)
    {
        Meal? meal = await context.Meals.FindAsync([id], cancellationToken);
        if (meal == null)
        {
            throw new MealNotFoundException(id);
        }

        meal.Name = request.Name;
        meal.Description = request.Description;
        meal.NumberOfServings = request.NumberOfServings;
        meal.Cuisine = request.Cuisine;
        meal.Type = request.Type;
        meal.Ingredients.Clear();

        await AddIngredientsToMeal(request.Ingredients, meal, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return meal;
    }

    public async Task<(List<Meal> Meals, int TotalCount)> GetPaginatedMeals(
        MealQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<Meal> meals = context.Meals.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            string term = query.SearchTerm.Trim();
            meals = meals.Where(x => x.Name.Contains(term));
        }

        if (query.FilterByMealTypeList.Count != 0)
        {
            meals = meals.Where(x => query.FilterByMealTypeList.Contains(x.Type));
        }

        if (query.FilterByCuisineTypeList.Count != 0)
        {
            meals = meals.Where(x => query.FilterByCuisineTypeList.Contains(x.Cuisine));
        }

        meals = query.IsDescending
            ? meals.OrderByDescending(x => x.Name)
            : meals.OrderBy(x => x.Name);

        int totalCount = await meals.CountAsync(cancellationToken);
        List<Meal> page = await meals
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (page, totalCount);
    }

    public async Task<Meal> DeleteMeal(Guid id, CancellationToken cancellationToken)
    {
        Meal? meal = await context.Meals.FindAsync([id], cancellationToken);
        if (meal == null)
        {
            throw new MealNotFoundException(id);
        }

        meal.IsDeleted = true;
        await context.SaveChangesAsync(cancellationToken);

        return meal;
    }

    public async Task CreateTestMeals(CancellationToken cancellationToken)
    {
        (string prefix, MealType Type)[] categories =
        [
            ("Test Strawberry short cake", MealType.Breakfast), ("Test Curry", MealType.Lunch),
            ("Test Meatloaf", MealType.Dinner), ("Test Roast Beef", MealType.Holiday)
        ];

        List<Meal> meals = new(100);

        foreach ((string prefix, MealType type) in categories)
        {
            for (int i = 0; i < 25; i++)
            {
                meals.Add(new Meal
                {
                    Name = $"{prefix} {i}",
                    Description = $"Test Description {i}",
                    Type = type,
                    NumberOfServings = 1,
                    IsDeleted = false
                });
            }
        }


        context.Meals.AddRange(meals);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task AddIngredientsToMeal(
        List<MealIngredient> requestedIngredients,
        Meal meal,
        CancellationToken cancellationToken)
    {
        if (requestedIngredients.Count > 0)
        {
            List<string> requestedIngredientNames = requestedIngredients
                .Select(x => x.Ingredient.Name.Trim())
                .Distinct()
                .ToList();

            Dictionary<string, Ingredient> existingIngredients = await context.Ingredients
                .Where(x => requestedIngredientNames.Contains(x.Name))
                .ToDictionaryAsync(x => x.Name, cancellationToken);

            foreach (MealIngredient requestedIngredient in requestedIngredients)
            {
                string ingredientName = requestedIngredient.Ingredient.Name.Trim();

                if (!existingIngredients.TryGetValue(ingredientName, out Ingredient? ingredient))
                {
                    ingredient = new Ingredient { Name = ingredientName };

                    context.Ingredients.Add(ingredient);
                    existingIngredients.Add(ingredientName, ingredient);
                }

                meal.Ingredients.Add(new MealIngredient
                {
                    MealId = meal.Id,
                    Ingredient = ingredient,
                    Quantity = requestedIngredient.Quantity,
                    Unit = requestedIngredient.Unit
                });
            }
        }
    }
}