namespace MealPlanner.Application.Exceptions;

public class PreparedMealNotFoundException(Guid id)
    : Exception($"Prepared meal with ID '{id}' was not found.");
