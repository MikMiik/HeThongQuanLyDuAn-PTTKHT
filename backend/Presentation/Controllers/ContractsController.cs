using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QldaApi.Application.Common;
using QldaApi.Application.Subsystems.PartnerContract;
using QldaApi.Domain.Enums;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/contracts")]
[Authorize(Roles = $"{nameof(VaiTroHeThong.LanhDao)},{nameof(VaiTroHeThong.TruongPhong)},{nameof(VaiTroHeThong.CanBoDuAn)},{nameof(VaiTroHeThong.ThanhVien)}")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ContractDto>>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] string? maDuAn,
        [FromQuery] string? maNhaThau,
        [FromQuery] string? hanHopDong,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var items = await _contractService.GetContractsAsync(
            currentUser, search, maDuAn, maNhaThau, hanHopDong, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ContractDto>>.Ok(items));
    }

    [HttpPost]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ContractDto>>> Create(
        [FromBody] CreateContractRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var created = await _contractService.CreateContractAsync(request, currentUser, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, ApiResponse<ContractDto>.Ok(created, "Contract created."));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<ContractDto>>> Update(
        string id,
        [FromBody] UpdateContractRequest request,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        var updated = await _contractService.UpdateContractAsync(id, request, currentUser, cancellationToken);
        return Ok(ApiResponse<ContractDto>.Ok(updated, "Contract updated."));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = nameof(VaiTroHeThong.TruongPhong))]
    public async Task<ActionResult<ApiResponse<object>>> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var currentUser = CurrentUserContext.FromPrincipal(User);
        await _contractService.DeleteContractAsync(id, currentUser, cancellationToken);
        return Ok(ApiResponse<object>.Ok(null, "Contract deleted."));
    }
}
