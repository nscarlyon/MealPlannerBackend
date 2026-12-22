using System.ComponentModel.DataAnnotations;

namespace MealPlanner.Infrastructure.Entities.Meals;

public class Meal
{
    public Guid Id { get; init; }

    [MaxLength(100)]
    public required string Name { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public int NumberOfServings { get; set; }
    
    public bool IsDeleted { get; set; }

    public MealType Type { get; set; } = MealType.None;

    public CuisineType Cuisine { get; set; } = CuisineType.None;

    public List<MealIngredient> Ingredients { get; set; } = [];
}