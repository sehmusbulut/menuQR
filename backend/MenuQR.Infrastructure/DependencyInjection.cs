using MenuQR.Application.Common.Interfaces;
using MenuQR.Infrastructure.MultiTenancy;
using Microsoft.Extensions.DependencyInjection;

namespace MenuQR.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ITenantContext, TenantContext>();

        return services;
    }
}
