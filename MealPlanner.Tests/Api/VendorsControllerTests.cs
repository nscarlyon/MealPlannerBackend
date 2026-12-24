using MealPlanner.Api.Controllers;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

using Microsoft.AspNetCore.Mvc;

using Moq;

using Xunit;

namespace MealPlanner.Tests.Api;

public class VendorsControllerTests
{
    private static readonly Guid VendorId = new("7c1d4a1e-2b7f-4e0d-8c64-1e7a2a1b8d21");
    private readonly VendorsController _controller;
    private readonly Mock<IVendorsService> _vendorService = new();

    public VendorsControllerTests()
    {
        _controller = new VendorsController(_vendorService.Object);
    }

    [Fact]
    public async Task Get_WithQuery_PassesQueryToServiceAndReturnsPaginatedResponse()
    {
        // Arrange
        PaginatedVendorRequest query = new()
        {
            PageNumber = 2,
            PageSize = 20,
            SearchTerm = "Fresh",
            IsDescending = false
        };
        _vendorService
            .Setup(x => x.GetPaginatedVendors(It.Is<VendorQuery>(q =>
                q.PageNumber == 2
                && q.PageSize == 20
                && q.SearchTerm == "Fresh"
                && !q.IsDescending), TestContext.Current.CancellationToken))
            .ReturnsAsync(([BuildVendor()], 21));

        // Act
        ActionResult<PaginatedVendorResponse> result =
            await _controller.Get(query, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        PaginatedVendorResponse response = Assert.IsType<PaginatedVendorResponse>(okResult.Value);
        AssertMatchesVendor(Assert.Single(response.Vendors));
        Assert.Equal(2, response.PageNumber);
        Assert.Equal(20, response.PageSize);
        Assert.Equal(21, response.TotalCount);
        Assert.Equal(2, response.TotalPages);
        Assert.Equal("Fresh", response.SearchTerm);
        Assert.False(response.IsDescending);
    }

    [Fact]
    public async Task GetById_ReturnsMappedVendorResponse()
    {
        // Arrange
        _vendorService
            .Setup(x => x.GetVendorById(VendorId, TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildVendor());

        // Act
        ActionResult<VendorResponse> result = await _controller.Get(VendorId, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        AssertMatchesVendor(Assert.IsType<VendorResponse>(okResult.Value));
    }

    [Fact]
    public async Task Post_PassesMappedEntityToServiceAndReturnsCreatedVendor()
    {
        // Arrange
        VendorRequest request = new() { Name = "Fresh Kitchen" };
        _vendorService
            .Setup(x => x.CreateVendor(
                It.Is<Vendor>(v => v.Name == "Fresh Kitchen"),
                TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildVendor());

        // Act
        ActionResult<VendorResponse> result = await _controller.Post(request, TestContext.Current.CancellationToken);

        // Assert
        CreatedAtActionResult createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(VendorsController.Get), createdResult.ActionName);
        Assert.Equal(VendorId, createdResult.RouteValues!["id"]);
        AssertMatchesVendor(Assert.IsType<VendorResponse>(createdResult.Value));
    }

    [Fact]
    public async Task Put_PassesMappedEntityToServiceAndReturnsUpdatedVendor()
    {
        // Arrange
        VendorRequest request = new() { Name = "Fresh Kitchen" };
        _vendorService
            .Setup(x => x.UpdateVendor(
                VendorId,
                It.Is<Vendor>(v => v.Name == "Fresh Kitchen"),
                TestContext.Current.CancellationToken))
            .ReturnsAsync(BuildVendor());

        // Act
        ActionResult<VendorResponse> result =
            await _controller.Put(VendorId, request, TestContext.Current.CancellationToken);

        // Assert
        OkObjectResult okResult = Assert.IsType<OkObjectResult>(result.Result);
        AssertMatchesVendor(Assert.IsType<VendorResponse>(okResult.Value));
    }

    [Fact]
    public async Task Delete_CallsServiceAndReturnsNoContent()
    {
        // Act
        ActionResult result = await _controller.Delete(VendorId, TestContext.Current.CancellationToken);

        // Assert
        Assert.IsType<NoContentResult>(result);
        _vendorService.Verify(x => x.DeleteVendor(VendorId, TestContext.Current.CancellationToken), Times.Once);
    }

    private static Vendor BuildVendor()
    {
        return new Vendor { Id = VendorId, Name = "Fresh Kitchen" };
    }

    private static void AssertMatchesVendor(VendorResponse response)
    {
        Assert.Equal(VendorId, response.Id);
        Assert.Equal("Fresh Kitchen", response.Name);
    }
}
