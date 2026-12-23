using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Api.DTOs.Mappings;

public static class VendorsMapper
{
    public static VendorResponse FromEntity(this Vendor vendor)
    {
        return new VendorResponse
        {
            Id = vendor.Id,
            Name = vendor.Name
        };
    }

    public static Vendor ToEntity(this VendorRequest request)
    {
        return new Vendor
        {
            Name = request.Name
        };
    }

    public static VendorQuery ToVendorQuery(this PaginatedVendorRequest request)
    {
        return new VendorQuery
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            SearchTerm = request.SearchTerm,
            IsDescending = request.IsDescending
        };
    }

    public static PaginatedVendorResponse ToPaginatedResponse(
        List<Vendor> vendors,
        PaginatedVendorRequest query,
        int totalCount)
    {
        return new PaginatedVendorResponse
        {
            Vendors = [.. vendors.Select(x => x.FromEntity())],
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize),
            SearchTerm = query.SearchTerm,
            IsDescending = query.IsDescending
        };
    }
}
