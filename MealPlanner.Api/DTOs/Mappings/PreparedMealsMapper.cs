using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Api.DTOs.Mappings;

public static class PreparedMealsMapper
{
    public static PreparedMealResponse FromEntity(this PreparedMeal preparedMeal)
    {
        return new PreparedMealResponse
        {
            Id = preparedMeal.Id,
            Name = preparedMeal.Name,
            VendorId = preparedMeal.VendorId,
            Description = preparedMeal.Description,
            Cuisine = preparedMeal.Cuisine
        };
    }

    public static PreparedMeal ToEntity(this PreparedMealRequest request)
    {
        return new PreparedMeal
        {
            Name = request.Name,
            VendorId = request.VendorId,
            // Loaded and assigned by the service, which also checks that the vendor exists.
            Vendor = null!,
            Description = request.Description,
            Cuisine = request.Cuisine
        };
    }

    public static PreparedMealQuery ToPreparedMealQuery(this PaginatedPreparedMealRequest request)
    {
        return new PreparedMealQuery
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            IsDescending = request.IsDescending,
            FilterByCuisineTypeList = request.FilterByCuisineTypeList
        };
    }

    public static PaginatedPreparedMealResponse ToPaginatedResponse(
        List<PreparedMeal> preparedMeals,
        PaginatedPreparedMealRequest query,
        int totalCount)
    {
        return new PaginatedPreparedMealResponse
        {
            PreparedMeals = [.. preparedMeals.Select(x => x.FromEntity())],
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
            SearchTerm = query.SearchTerm,
            IsDescending = query.IsDescending,
            FilterByCuisineTypeList = query.FilterByCuisineTypeList
        };
    }
}
