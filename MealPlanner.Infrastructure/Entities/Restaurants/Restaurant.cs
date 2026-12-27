using System.ComponentModel.DataAnnotations;

using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Infrastructure.Entities.Restaurants;

public class Restaurant
{
    public Guid Id { get; init; }

    [MaxLength(100)]
    public required string Name { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public CuisineType Cuisine { get; set; } = CuisineType.None;
    
    public bool IsDeleted { get; set; }
}