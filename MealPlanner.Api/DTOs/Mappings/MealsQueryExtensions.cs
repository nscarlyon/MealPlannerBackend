using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Application.Meals;

namespace MealPlanner.Api.DTOs.Mappings;

public static class MealQueryExtensions
{
    public static MealQuery ToMealQuery(
        this PaginatedMealRequest request)
    {
        return new MealQuery
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            IsDescending = request.IsDescending,
            FilterByMealTypeList = request.FilterByMealTypeList,
            FilterByCuisineTypeList = request.FilterByCuisineTypeList
        };
    }
}