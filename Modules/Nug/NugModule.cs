using Microsoft.Extensions.DependencyInjection;

namespace Modules.Nug;

public static class NugModule
{
    public static IServiceCollection AddNugModule(this IServiceCollection services)
    {
        return services;
    }
}
