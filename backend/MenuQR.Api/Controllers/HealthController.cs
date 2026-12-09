using MenuQR.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MenuQR.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ITenantContext _tenantContext;

    public HealthController(ITenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            service = "MenuQR.Api",
            tenantId = _tenantContext.TenantId,
            tenantSlug = _tenantContext.TenantSlug,
            timestamp = DateTime.UtcNow
        });
    }
}
