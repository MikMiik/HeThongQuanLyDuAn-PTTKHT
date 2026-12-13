using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.PartnerContract;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Authorize]
public class PartnersController : ControllerBase
{
    private readonly IPartnerService _partnerService;

    public PartnersController(IPartnerService partnerService)
    {
        _partnerService = partnerService;
    }

    [HttpGet("api/investors")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<InvestorDto>>>> GetInvestors(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var items = await _partnerService.GetInvestorsAsync(search, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<InvestorDto>>.Ok(items));
    }

    [HttpPost("api/investors")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<InvestorDto>>> CreateInvestor(
        [FromBody] InvestorRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _partnerService.CreateInvestorAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<InvestorDto>.Ok(created, "Investor created."));
    }

    [HttpPut("api/investors/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<InvestorDto>>> UpdateInvestor(
        string id,
        [FromBody] InvestorRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _partnerService.UpdateInvestorAsync(id, request, cancellationToken);
        return Ok(ApiResponse<InvestorDto>.Ok(updated, "Investor updated."));
    }

    [HttpDelete("api/investors/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<object>>> DeleteInvestor(
        string id,
        CancellationToken cancellationToken)
    {
        await _partnerService.DeleteInvestorAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Investor deleted."));
    }

    [HttpGet("api/contractors")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContractorDto>>>> GetContractors(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var items = await _partnerService.GetContractorsAsync(search, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ContractorDto>>.Ok(items));
    }

    [HttpPost("api/contractors")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ContractorDto>>> CreateContractor(
        [FromBody] ContractorRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _partnerService.CreateContractorAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ContractorDto>.Ok(created, "Contractor created."));
    }

    [HttpPut("api/contractors/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ContractorDto>>> UpdateContractor(
        string id,
        [FromBody] ContractorRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _partnerService.UpdateContractorAsync(id, request, cancellationToken);
        return Ok(ApiResponse<ContractorDto>.Ok(updated, "Contractor updated."));
    }

    [HttpDelete("api/contractors/{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<object>>> DeleteContractor(
        string id,
        CancellationToken cancellationToken)
    {
        await _partnerService.DeleteContractorAsync(id, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Contractor deleted."));
    }
}
