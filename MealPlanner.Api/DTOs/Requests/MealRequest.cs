using System.ComponentModel.DataAnnotations;

using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Api.DTOs.Requests;

public record MealRequest
{
    public Guid Id { get; init; }

    [StringLength(100)] public required string Name { get; init; }

    public string? Description { get; init; }

    [Range(0, 100)] public int NumberOfServings { get; init; }

    public MealType Type { get; init; }

    public CuisineType Cuisine { get; init; } = CuisineType.None;

    public List<MealIngredientResponse> Ingredients { get; init; } = [];
}