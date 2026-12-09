using MenuQR.Application.Common.Interfaces;

namespace MenuQR.Infrastructure.MultiTenancy;

public class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }
    public string? TenantSlug { get; private set; }
    public bool HasTenant => TenantId.HasValue || !string.IsNullOrWhiteSpace(TenantSlug);

    public void SetTenant(Guid? tenantId, string? tenantSlug = null)
    {
        TenantId = tenantId;
        TenantSlug = string.IsNullOrWhiteSpace(tenantSlug) ? null : tenantSlug.Trim();
    }
}
