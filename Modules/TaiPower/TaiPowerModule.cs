using Microsoft.Extensions.DependencyInjection;
using Modules.TaiPower.Services;

namespace Modules.TaiPower;

public static class TaiPowerModule
{
    public static IServiceCollection AddTaiPowerModule(this IServiceCollection services)
    {
        services.AddScoped<FontService>();
        services.AddScoped<ExcelService>();
        services.AddScoped<ChartService>();
        services.AddScoped<HtmlChartService>();
        services.AddScoped<WordExportService>();
        services.AddScoped<PdfExportService>();

        services.AddHttpClient<TaiPowerChartService>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });
        services.AddScoped<TaiPowerChartService>();

        return services;
    }
}
