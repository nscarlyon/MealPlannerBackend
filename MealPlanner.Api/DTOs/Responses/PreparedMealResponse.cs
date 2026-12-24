using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Responses;

public record PreparedMealResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public required Guid VendorId { get; init; }

    public string? Description { get; init; }

    public CuisineType Cuisine { get; init; } = CuisineType.None;
}
