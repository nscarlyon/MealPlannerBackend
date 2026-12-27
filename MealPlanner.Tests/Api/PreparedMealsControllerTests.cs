using MealPlanner.Api.Controllers;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.Meals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

using Microsoft.AspNetCore.Mvc;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Api;

public class PreparedMealsControllerTests
{
    private static readonly Guid PreparedMealId = new("9f4b1c72-6d0e-4a85-b3f1-8c2a5e7d9b01");
    private static readonly Guid VendorId = new("9f4b1c72-6d0e-4a85-b3f1-8c2a5e7d9b02");
    private readonly PreparedMealsController _controller;
    private readonly Mock<IPreparedMealsService> _preparedMealsService = new();

    public PreparedMealsControllerTests()
    {
        _controller = new PreparedMealsController(_preparedMealsService.Object);
    }

    [Fact]
    public async Task Post_PassesMappedEntityToServiceAndReturnsCreatedPreparedMeal()
    {
        // Arrange
        PreparedMealRequest request = new()
        {
            Name = "Chicken Bowl",
            VendorId = VendorId,
            Description = "Rice and chicken",
            Cuisine = CuisineType.Korean
        };
        _preparedMealsService
            .Setup(x => x.CreatePreparedMeal(
                It.Is<PreparedMeal>(m =>
                    m.Name == "Chicken Bowl"
                    && m.VendorId == VendorId
                    && m.Description == "Rice and chicken"
                    && m.Cuisine == CuisineType.Korean),
                TestContext.Current.CancellationToken))
            .ReturnsAsync(new PreparedMeal
            {
                Id = PreparedMealId,
                Name = "Chicken Bowl",
                VendorId = VendorId,
                Vendor = new Vendor { Id = VendorId, Name = "Fresh Kitchen" },
                Description = "Rice and chicken",
                Cuisine = CuisineType.Korean
            });

        // Act
        ActionResult<PreparedMealResponse> result =
            await _controller.Post(request, TestContext.Current.CancellationToken);

        // Assert
        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(PreparedMealsController.Get), createdResult.ActionName);
        Assert.Equal(PreparedMealId, createdResult.RouteValues!["id"]);
        PreparedMealResponse response = Assert.IsType<PreparedMealResponse>(createdResult.Value);
        Assert.Equal(PreparedMealId, response.Id);
        Assert.Equal("Chicken Bowl", response.Name);
        Assert.Equal(VendorId, response.VendorId);
        Assert.Equal("Rice and chicken", response.Description);
        Assert.Equal(CuisineType.Korean, response.Cuisine);
    }

    [Fact]
    public async Task Get_WithQuery_PassesQueryToServiceAndReturnsPaginatedResponse()
    {
        // Arrange
        PaginatedPreparedMealRequest query = new()
        {
            PageNumber = 2,
            PageSize = 20,
            SearchTerm = "Bowl",
            IsDescending = false,
            FilterByCuisineTypeList = [CuisineType.Korean]
        };
        _preparedMealsService
            .Setup(x => x.GetPaginatedPreparedMeals(It.Is<PreparedMealQuery>(q =>
                q.PageNumber == 2
                && q.PageSize == 20
                && q.SearchTerm == "Bowl"
                && !q.IsDescending
                && q.FilterByCuisineTypeList.Contains(CuisineType.Korean)), TestContext.Current.CancellationToken))
            .ReturnsAsync(([BuildPreparedMeal()], 21));

        // Act
        ActionResult<PaginatedPreparedMealResponse> result =
            await _controller.Get(query, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        PaginatedPreparedMealResponse response = Assert.IsType<PaginatedPreparedMealResponse>(okResult.Value);
        Assert.Equal(PreparedMealId, Assert.Single(response.PreparedMeals).Id);
        Assert.Equal(21, response.TotalCount);
        Assert.Equal(2, response.TotalPages);
    }

    [Fact]
    public async Task GetById_ReturnsMappedPreparedMealResponse()
    {
        // Arrange
        _preparedMealsService
            .Setup(x => x.GetPreparedMealById(PreparedMealId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildPreparedMeal());

        // Act
        ActionResult<PreparedMealResponse> result =
            await _controller.Get(PreparedMealId, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(PreparedMealId, Assert.IsType<PreparedMealResponse>(okResult.Value).Id);
    }

    [Fact]
    public async Task Put_PassesMappedEntityToServiceAndReturnsUpdatedPreparedMeal()
    {
        // Arrange
        PreparedMealRequest request = new() { Name = "Chicken Bowl", VendorId = VendorId };
        _preparedMealsService
            .Setup(x => x.UpdatePreparedMeal(
                PreparedMealId,
                It.Is<PreparedMeal>(m => m.Name == "Chicken Bowl" && m.VendorId == VendorId),
                TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildPreparedMeal());

        // Act
        ActionResult<PreparedMealResponse> result =
            await _controller.Put(PreparedMealId, request, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(PreparedMealId, Assert.IsType<PreparedMealResponse>(okResult.Value).Id);
    }

    [Fact]
    public async Task Delete_CallsServiceAndReturnsNoContent()
    {
        // Act
        ActionResult result = await _controller.Delete(PreparedMealId, TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _preparedMealsService.Verify(
            x => x.DeletePreparedMeal(PreparedMealId, TestContext.Current.CancellationToken), Times.Once);
    }

    private static PreparedMeal BuildPreparedMeal()
    {
        return new PreparedMeal { Id = PreparedMealId, Name = "Chicken Bowl", VendorId = VendorId, Vendor = null! };
    }
}
