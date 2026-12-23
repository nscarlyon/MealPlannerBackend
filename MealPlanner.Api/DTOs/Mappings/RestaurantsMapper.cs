using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.Restaurants;
using MealPlanner.Infrastructure.Entities.Restaurants;

namespace MealPlanner.Api.DTOs.Mappings;

public static class RestaurantsMapper
{
    public static RestaurantResponse FromEntity(this Restaurant restaurant)
    {
        return new RestaurantResponse
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Description = restaurant.Description,
            Cuisine = restaurant.Cuisine
        };
    }

    public static Restaurant ToEntity(this RestaurantRequest request)
    {
        return new Restaurant
        {
            Name = request.Name,
            Description = request.Description,
            Cuisine = request.Cuisine
        };
    }

    public static RestaurantQuery ToRestaurantQuery(this PaginatedRestaurantRequest request)
    {
        return new RestaurantQuery
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            IsDescending = request.IsDescending,
            FilterByCuisineTypeList = request.FilterByCuisineTypeList
        };
    }

    public static PaginatedRestaurantResponse ToPaginatedResponse(
        List<Restaurant> restaurants,
        PaginatedRestaurantRequest query,
        int totalCount)
    {
        return new PaginatedRestaurantResponse
        {
            Restaurants = [.. restaurants.Select(x => x.FromEntity())],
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
