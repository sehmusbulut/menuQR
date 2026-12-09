using MenuQR.Application.Common.Interfaces;

namespace MenuQR.Api.Middleware;

public class TenantResolutionMiddleware
{
    private const string TenantIdHeader = "X-Tenant-Id";
    private const string TenantSlugHeader = "X-Tenant-Slug";

    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        Guid? tenantId = null;
        if (context.Request.Headers.TryGetValue(TenantIdHeader, out var rawTenantId) &&
            Guid.TryParse(rawTenantId.ToString(), out var parsedTenantId))
        {
            tenantId = parsedTenantId;
        }

        string? tenantSlug = null;
        if (context.Request.Headers.TryGetValue(TenantSlugHeader, out var rawSlug))
        {
            tenantSlug = rawSlug.ToString();
        }

        if (tenantId.HasValue || !string.IsNullOrWhiteSpace(tenantSlug))
        {
            tenantContext.SetTenant(tenantId, tenantSlug);
        }

        await _next(context);
    }
}
