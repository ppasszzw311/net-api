using Microsoft.Extensions.DependencyInjection;

namespace Modules.Common;

public static class CommonModule
{
    public static IServiceCollection AddCommonModule(this IServiceCollection services)
    {
        return services;
    }
}
