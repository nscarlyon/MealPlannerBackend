using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Responses;

public record RestaurantResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public CuisineType Cuisine { get; init; } = CuisineType.None;
}
