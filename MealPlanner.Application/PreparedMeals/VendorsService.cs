using MealPlanner.Application.Exceptions;
using MealPlanner.Infrastructure.Entities.PreparedMeals;
using MealPlanner.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace MealPlanner.Application.PreparedMeals;

public class VendorsService(MealPlannerDbContext context) : IVendorsService
{
    public async Task<Vendor> GetVendorById(Guid id, CancellationToken cancellationToken)
    {
        Vendor? vendor = await context.Vendors
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return vendor ?? throw new VendorNotFoundException(id);
    }

    public async Task<(List<Vendor> Vendors, int TotalCount)> GetPaginatedVendors(
        VendorQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<Vendor> vendors = context.Vendors.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            string term = query.SearchTerm.Trim();
            vendors = vendors.Where(x => x.Name.Contains(term));
        }

        vendors = query.IsDescending
            ? vendors.OrderByDescending(x => x.Name).ThenBy(x => x.Id)
            : vendors.OrderBy(x => x.Name).ThenBy(x => x.Id);

        int totalCount = await vendors.CountAsync(cancellationToken);
        List<Vendor> page = await vendors
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (page, totalCount);
    }

    public async Task<Vendor> CreateVendor(Vendor vendor, CancellationToken cancellationToken)
    {
        context.Vendors.Add(vendor);
        await context.SaveChangesAsync(cancellationToken);

        return vendor;
    }

    public async Task<Vendor> UpdateVendor(Guid id, Vendor request, CancellationToken cancellationToken)
    {
        Vendor? vendor = await context.Vendors.FindAsync([id], cancellationToken);
        if (vendor == null)
        {
            throw new VendorNotFoundException(id);
        }

        vendor.Name = request.Name;

        await context.SaveChangesAsync(cancellationToken);

        return vendor;
    }

    public async Task DeleteVendor(Guid id, CancellationToken cancellationToken)
    {
        Vendor? vendor = await context.Vendors.FindAsync([id], cancellationToken);
        if (vendor == null)
        {
            throw new VendorNotFoundException(id);
        }

        context.Vendors.Remove(vendor);
        await context.SaveChangesAsync(cancellationToken);
    }
}
