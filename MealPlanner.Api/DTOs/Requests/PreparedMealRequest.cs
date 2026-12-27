using System.ComponentModel.DataAnnotations;

using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Requests;

public record PreparedMealRequest
{
    [StringLength(100)]
    public required string Name { get; init; }

    public required Guid VendorId { get; init; }

    [StringLength(500)]
    public string? Description { get; init; }

    public CuisineType Cuisine { get; init; } = CuisineType.None;
}
