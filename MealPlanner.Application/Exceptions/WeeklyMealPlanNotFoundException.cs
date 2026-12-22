namespace MealPlanner.Application.Exceptions;

public class WeeklyMealPlanNotFoundException : Exception
{
    public WeeklyMealPlanNotFoundException(Guid id)
        : base(CreateMessage("ID", id))
    {
    }

    public WeeklyMealPlanNotFoundException(DateOnly startDate)
        : base(CreateMessage("start date", startDate))
    {
    }

    private static string CreateMessage<T>(string fieldName, T value)
    {
        return $"Weekly meal plan with {fieldName} '{value}' was not found.";
    }
}