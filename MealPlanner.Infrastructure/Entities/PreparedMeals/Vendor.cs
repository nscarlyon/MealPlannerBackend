using System.ComponentModel.DataAnnotations;

namespace MealPlanner.Infrastructure.Entities.PreparedMeals;

public class Vendor
{
    public Guid Id { get; set; }
    
    [MaxLength(100)]
    public required string Name { get; set; }
    
    public bool IsDeleted { get; set; }

    public ICollection<PreparedMeal> PreparedMeals { get; set; } = [];
}