using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Application.PreparedMeals;

public interface IVendorsService
{
    Task<Vendor> GetVendorById(Guid id);
    Task<(List<Vendor> Vendors, int TotalCount)> GetPaginatedVendors(VendorQuery query);
    Task<Vendor> CreateVendor(Vendor vendor);
    Task<Vendor> UpdateVendor(Guid id, Vendor request);
    Task DeleteVendor(Guid id);
}
