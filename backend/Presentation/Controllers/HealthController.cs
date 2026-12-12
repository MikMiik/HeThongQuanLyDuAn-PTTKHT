using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QldaApi.Application.Common;
using QldaApi.Infrastructure.Persistence;

namespace QldaApi.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly QldaDbContext _db;

    public HealthController(QldaDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<object>>> Get(CancellationToken cancellationToken)
    {
        var canConnect = await _db.Database.CanConnectAsync(cancellationToken);
        if (!canConnect)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                ApiResponse<object>.Fail("Database connection failed."));
        }

        var tableCount = await _db.Database
            .SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM information_schema.tables WHERE table_schema = DATABASE() AND table_name <> '__EFMigrationsHistory'")
            .SingleAsync(cancellationToken);

        var accountCount = await _db.TaiKhoans.CountAsync(cancellationToken);
        var projectCount = await _db.DuAns.CountAsync(cancellationToken);

        return Ok(ApiResponse<object>.Ok(new
        {
            status = "Healthy",
            database = "Connected",
            tableCount,
            accountCount,
            projectCount,
            timestamp = DateTime.UtcNow
        }, "Service is healthy."));
    }
}
