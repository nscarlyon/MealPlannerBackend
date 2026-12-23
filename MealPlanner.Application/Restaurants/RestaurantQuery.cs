using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Application.Restaurants;

public class RestaurantQuery
{
    public int PageNumber { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? SearchTerm { get; init; }

    public bool IsDescending { get; init; } = true;

    public List<CuisineType> FilterByCuisineTypeList { get; init; } = [];
}
