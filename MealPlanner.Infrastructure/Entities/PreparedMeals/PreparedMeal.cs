using System.ComponentModel.DataAnnotations;

using MealPlanner.Infrastructure.Entities.Meals;

namespace MealPlanner.Infrastructure.Entities.PreparedMeals;

public class PreparedMeal
{
    public Guid Id { get; init; }

    [MaxLength(100)]
    public required string Name { get; set; }

    public required Guid VendorId { get; set; }
    
    public required Vendor Vendor { get; set; }
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    public CuisineType Cuisine { get; set; } = CuisineType.None;
    
    public bool IsDeleted { get; set; }
}