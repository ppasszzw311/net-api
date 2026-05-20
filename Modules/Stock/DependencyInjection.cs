using Microsoft.Extensions.DependencyInjection;

namespace Modules.Stock;

public static class DependencyInjection
{
    public static IServiceCollection AddStockModule(this IServiceCollection services)
    {
        return services;
    }
}
