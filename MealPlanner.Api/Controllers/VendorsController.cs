using MealPlanner.Api.DTOs.Mappings;
using MealPlanner.Api.DTOs.Requests;
using MealPlanner.Api.DTOs.Responses;
using MealPlanner.Application.PreparedMeals;
using MealPlanner.Infrastructure.Entities.PreparedMeals;

using Microsoft.AspNetCore.Mvc;

namespace MealPlanner.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VendorsController(IVendorsService vendorsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedVendorResponse>> Get(
        [FromQuery] PaginatedVendorRequest query,
        CancellationToken cancellationToken)
    {
        (List<Vendor> vendors, int totalCount) =
            await vendorsService.GetPaginatedVendors(query.ToVendorQuery(), cancellationToken);
        return Ok(VendorsMapper.ToPaginatedResponse(vendors, query, totalCount));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VendorResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        Vendor result = await vendorsService.GetVendorById(id, cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpPost]
    public async Task<ActionResult<VendorResponse>> Post(
        [FromBody] VendorRequest request,
        CancellationToken cancellationToken)
    {
        Vendor result = await vendorsService.CreateVendor(request.ToEntity(), cancellationToken);
        return CreatedAtAction(
            nameof(Get),
            new { id = result.Id },
            result.FromEntity());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VendorResponse>> Put(
        Guid id,
        [FromBody] VendorRequest request,
        CancellationToken cancellationToken)
    {
        Vendor result = await vendorsService.UpdateVendor(id, request.ToEntity(), cancellationToken);
        return Ok(result.FromEntity());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await vendorsService.DeleteVendor(id, cancellationToken);
        return NoContent();
    }
}
