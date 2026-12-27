using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Responses;

public record PaginatedPreparedMealResponse
{
    public required List<PreparedMealResponse> PreparedMeals { get; init; }

    public int PageNumber { get; init; }

    public int PageSize { get; init; }

    public int TotalPages { get; init; }

    public int TotalCount { get; init; }

    public string? SearchTerm { get; init; }

    public bool IsDescending { get; init; }

    public List<CuisineType> FilterByCuisineTypeList { get; init; } = [];
}
