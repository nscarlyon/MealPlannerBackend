using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Responses;

public record PaginatedMeal
{
    public required Guid Id { get; set; }

    public required string Name { get; set; }

    public MealType Type { get; set; }

    public CuisineType? Cuisine { get; set; }
}