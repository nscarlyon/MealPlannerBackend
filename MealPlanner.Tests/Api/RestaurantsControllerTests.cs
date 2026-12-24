using MealPlanner.Api.Controllers;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.Restaurants;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.Restaurants;

using Microsoft.AspNetCore.Mvc;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Api;

public class RestaurantsControllerTests
{
    private static readonly Guid RestaurantId = new("5b0c3f0e-6d0b-4f1c-9a53-0d6f1f0a7c11");
    private readonly RestaurantsController _controller;
    private readonly Mock<IRestaurantsService> _restaurantsService = new();

    public RestaurantsControllerTests()
    {
        _controller = new RestaurantsController(_restaurantsService.Object);
    }

    [Fact]
    public async Task Get_WithQuery_PassesQueryToServiceAndReturnsPaginatedResponse()
    {
        // Arrange
        PaginatedRestaurantRequest query = new()
        {
            PageNumber = 2,
            PageSize = 20,
            SearchTerm = "Trattoria",
            IsDescending = false,
            FilterByCuisineTypeList = [CuisineType.Italian]
        };
        _restaurantsService
            .Setup(x => x.GetPaginatedRestaurants(It.Is<RestaurantQuery>(q =>
                q.PageNumber == 2
                && q.PageSize == 20
                && q.SearchTerm == "Trattoria"
                && !q.IsDescending
                && q.FilterByCuisineTypeList.Single() == CuisineType.Italian), TestContext.Current.CancellationToken))
            .ReturnsAsync(([BuildRestaurant()], 21));

        // Act
        ActionResult<PaginatedRestaurantResponse> result =
            await _controller.Get(query, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        PaginatedRestaurantResponse response = Assert.IsType<PaginatedRestaurantResponse>(okResult.Value);
        AssertMatchesRestaurant(Assert.Single(response.Restaurants));
        Assert.Equal(2, response.PageNumber);
        Assert.Equal(20, response.PageSize);
        Assert.Equal(21, response.TotalCount);
        Assert.Equal(2, response.TotalPages);
        Assert.Equal("Trattoria", response.SearchTerm);
        Assert.False(response.IsDescending);
        Assert.Equal([CuisineType.Italian], response.FilterByCuisineTypeList);
    }

    [Fact]
    public async Task GetById_ReturnsMappedRestaurantResponse()
    {
        // Arrange
        _restaurantsService
            .Setup(x => x.GetRestaurantById(RestaurantId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildRestaurant());

        // Act
        ActionResult<RestaurantResponse> result =
            await _controller.Get(RestaurantId, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        AssertMatchesRestaurant(Assert.IsType<RestaurantResponse>(okResult.Value));
    }

    [Fact]
    public async Task Post_PassesMappedEntityToServiceAndReturnsCreatedRestaurant()
    {
        // Arrange
        RestaurantRequest request = new()
        {
            Name = "Trattoria",
            Description = "Fresh pasta",
            Cuisine = CuisineType.Italian
        };
        _restaurantsService
            .Setup(x => x.CreateRestaurant(It.Is<Restaurant>(r =>
                r.Name == "Trattoria"
                && r.Description == "Fresh pasta"
                && r.Cuisine == CuisineType.Italian), TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildRestaurant());

        // Act
        ActionResult<RestaurantResponse> result =
            await _controller.Post(request, TestContext.Current.CancellationToken);

        // Assert
        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(RestaurantsController.Get), createdResult.ActionName);
        Assert.Equal(RestaurantId, createdResult.RouteValues!["id"]);
        AssertMatchesRestaurant(Assert.IsType<RestaurantResponse>(createdResult.Value));
    }

    [Fact]
    public async Task Put_PassesMappedEntityToServiceAndReturnsUpdatedRestaurant()
    {
        // Arrange
        RestaurantRequest request = new()
        {
            Name = "Trattoria",
            Description = "Fresh pasta",
            Cuisine = CuisineType.Italian
        };
        _restaurantsService
            .Setup(x => x.UpdateRestaurant(RestaurantId, It.Is<Restaurant>(r =>
                r.Name == "Trattoria"
                && r.Description == "Fresh pasta"
                && r.Cuisine == CuisineType.Italian), TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildRestaurant());

        // Act
        ActionResult<RestaurantResponse> result =
            await _controller.Put(RestaurantId, request, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        AssertMatchesRestaurant(Assert.IsType<RestaurantResponse>(okResult.Value));
    }

    [Fact]
    public async Task Delete_CallsServiceAndReturnsNoContent()
    {
        // Act
        ActionResult result = await _controller.Delete(RestaurantId, TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _restaurantsService.Verify(x => x.DeleteRestaurant(RestaurantId, TestContext.Current.CancellationToken), Times.Once);
    }

    private static Restaurant BuildRestaurant()
    {
        return new Restaurant
        {
            Id = RestaurantId,
            Name = "Trattoria",
            Description = "Fresh pasta",
            Cuisine = CuisineType.Italian
        };
    }

    private static void AssertMatchesRestaurant(RestaurantResponse response)
    {
        Assert.Equal(RestaurantId, response.Id);
        Assert.Equal("Trattoria", response.Name);
        Assert.Equal("Fresh pasta", response.Description);
        Assert.Equal(CuisineType.Italian, response.Cuisine);
    }
}
