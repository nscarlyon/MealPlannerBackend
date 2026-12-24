using MealPlanner.Api.Controllers;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.Meals;
using MealPlanner.Infrastructure.Entities.Meals;

using Microsoft.AspNetCore.Mvc;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Api;

public class MealsControllerTests
{
    private readonly Mock<IMealsService> _mealsService = new();
    private readonly MealsController _controller;

    public MealsControllerTests()
    {
        _controller = new MealsController(_mealsService.Object);
    }

    [Fact]
    public async Task Get_WithQuery_ReturnsPaginatedMealResponse()
    {
        // Arrange
        PaginatedMealRequest query = new()
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = "Curry",
            IsDescending = true,
            FilterByMealTypeList = [MealType.Dinner],
            FilterByCuisineTypeList = [CuisineType.Indian]
        };
        Meal meal = new()
        {
            Id = Guid.NewGuid(),
            Name = "Vegetable Curry",
            Type = MealType.Dinner,
            Cuisine = CuisineType.Indian
        };
        _mealsService
            .Setup(x => x.GetPaginatedMeals(It.IsAny<MealQuery>(), TestContext.Current.CancellationToken))
            .ReturnsAsync(([meal], 1));

        // Act
        ActionResult<PaginatedMealResponse> result =
            await _controller.Get(query, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        PaginatedMealResponse response = Assert.IsType<PaginatedMealResponse>(okResult.Value);
        Assert.Equal(1, response.TotalCount);
        Assert.Single(response.Meals);
        Assert.Equal(meal.Name, response.Meals[0].Name);
    }

    [Fact]
    public async Task GetById_ReturnsMappedMealResponse()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Meal meal = new()
        {
            Id = id,
            Name = "Pasta",
            Description = "Delicious",
            NumberOfServings = 2,
            Type = MealType.Dinner,
            Cuisine = CuisineType.Italian,
            Ingredients =
            [
                new MealIngredient
                {
                    Quantity = 200,
                    Unit = UnitOfMeasurement.Gram,
                    Ingredient = new Ingredient { Id = Guid.NewGuid(), Name = "Pasta" }
                }
            ]
        };
        _mealsService.Setup(x => x.GetMealById(id, TestContext.Current.CancellationToken)).ReturnsAsync(meal);

        // Act
        ActionResult<MealResponse> result = await _controller.Get(id, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        MealResponse response = Assert.IsType<MealResponse>(okResult.Value);
        Assert.Equal(id, response.Id);
        Assert.Equal(meal.Name, response.Name);
        Assert.Single(response.Ingredients);
        Assert.Equal("Pasta", response.Ingredients[0].Name);
    }

    [Fact]
    public async Task Post_PassesEntityToServiceAndReturnsCreatedMeal()
    {
        // Arrange
        MealRequest request = new()
        {
            Name = "Vegetable Curry",
            Description = "A mildly spicy curry",
            NumberOfServings = 4,
            Type = MealType.Dinner
        };
        Meal createdMeal = new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            NumberOfServings = request.NumberOfServings,
            Type = request.Type
        };
        _mealsService
            .Setup(x => x.CreateMeal(It.IsAny<Meal>(), TestContext.Current.CancellationToken))
            .ReturnsAsync(createdMeal);

        // Act
        ActionResult<MealResponse> actionResult =
            await _controller.Post(request, TestContext.Current.CancellationToken);

        // Assert
        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        Assert.Equal(nameof(MealsController.Get), createdResult.ActionName);
        Assert.Equal(createdMeal.Id, createdResult.RouteValues!["id"]);
        MealResponse response = Assert.IsType<MealResponse>(createdResult.Value);
        Assert.Equal(createdMeal.Id, response.Id);
        Assert.Equal(createdMeal.Name, response.Name);
        _mealsService.Verify(
            x => x.CreateMeal(It.Is<Meal>(m => m.Name == request.Name), TestContext.Current.CancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Put_PassesEntityToServiceAndReturnsUpdatedMeal()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        MealRequest request = new()
        {
            Name = "Vegetable Curry Updated",
            Description = "Extra spicy curry",
            NumberOfServings = 6,
            Type = MealType.Dinner
        };
        Meal updatedMeal = new()
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            NumberOfServings = request.NumberOfServings,
            Type = request.Type
        };
        _mealsService
            .Setup(x => x.UpdateMeal(id, It.IsAny<Meal>(), TestContext.Current.CancellationToken))
            .ReturnsAsync(updatedMeal);

        // Act
        ActionResult<MealResponse> actionResult =
            await _controller.Put(id, request, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        MealResponse response = Assert.IsType<MealResponse>(okResult.Value);
        Assert.Equal(id, response.Id);
        Assert.Equal(request.Name, response.Name);
        _mealsService.Verify(
            x => x.UpdateMeal(id, It.Is<Meal>(m => m.Name == request.Name), TestContext.Current.CancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task Delete_CallsServiceAndReturnsNoContent()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Meal deletedMeal = new() { Id = id, Name = "Deleted Meal", IsDeleted = true };
        _mealsService.Setup(x => x.DeleteMeal(id, TestContext.Current.CancellationToken)).ReturnsAsync(deletedMeal);

        // Act
        ActionResult<MealResponse> actionResult = await _controller.Delete(id, TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<NoContentResult>(actionResult.Result);
        _mealsService.Verify(x => x.DeleteMeal(id, TestContext.Current.CancellationToken), Times.Once);
    }

    [Fact]
    public async Task PostTest_CallsServiceAndReturnsNoContent()
    {
        // Act
        ActionResult actionResult = await _controller.PostTest(TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<NoContentResult>(actionResult);
        _mealsService.Verify(x => x.CreateTestMeals(TestContext.Current.CancellationToken), Times.Once);
    }
}
