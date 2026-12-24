using MealPlanner.Infrastructure.Entities.PreparedMeals;

namespace MealPlanner.Application.PreparedMeals;

public interface IVendorsService
{
    Task<Vendor> GetVendorById(Guid id, CancellationToken cancellationToken);
    Task<(List<Vendor> Vendors, int TotalCount)> GetPaginatedVendors(
        VendorQuery query,
        CancellationToken cancellationToken);
    Task<Vendor> CreateVendor(Vendor vendor, CancellationToken cancellationToken);
    Task<Vendor> UpdateVendor(Guid id, Vendor request, CancellationToken cancellationToken);
    Task DeleteVendor(Guid id, CancellationToken cancellationToken);
}
