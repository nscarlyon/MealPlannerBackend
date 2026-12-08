using MealPlanner.Application.MealPlan;

using Xunit;

namespace MealPlanner.Tests.Application;

public class ValidatorTests
{
    [Fact]
    public void ShouldBeMonday()
    {
        var validator = new MustBeMonday();
        var mondayDateOnly = new DateOnly(2026, 12, 7);
        var isValid = validator.IsValid(mondayDateOnly);
        Assert.True(isValid);
    }
    
    [Fact]
    public void ShouldBeDate()
    {
        var validator = new MustBeMonday();
        const string notDate = "notDate";
        var isValid = validator.IsValid(notDate);
        Assert.False(isValid);
    }
    
    [Fact]
    public void ShouldReturnFalseForInvalidDate()
    {
        var validator = new MustBeMonday();
        var tuesdayDateOnly = new DateOnly(2026, 12, 8);
        var isValid = validator.IsValid(tuesdayDateOnly);
        Assert.False(isValid);
    }
}