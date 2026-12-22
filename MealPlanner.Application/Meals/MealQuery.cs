using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Application.Meals;

public class MealQuery
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? SearchTerm { get; init; }

    public bool IsDescending { get; init; } = true;

    public List<MealType> FilterByMealTypeList { get; init; } = [];

    public List<CuisineType> FilterByCuisineTypeList { get; init; } = [];
}