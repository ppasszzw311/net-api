using Microsoft.Extensions.DependencyInjection;
using Modules.LineBot.Configuration;
using Modules.LineBot.Services;
using Modules.LineBot.Services.PushMessage;
using Modules.LineBot.Services.Strategies;

namespace Modules.LineBot;

public static class LineBotModule
{
    public const string HttpClientName = "LineBot";

    public static IServiceCollection AddLineBotModule(this IServiceCollection services)
    {
        services.AddSingleton<LineBotConfig>();

        services.AddHttpClient(HttpClientName, (serviceProvider, client) =>
        {
            var config = serviceProvider.GetRequiredService<LineBotConfig>();
            client.BaseAddress = new Uri("https://api.line.me/v2/bot/message/reply");
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config.ChannelAccessToken}");
        });

        services.AddScoped<LineService>();
        services.AddScoped<PushMessageService>();
        services.AddScoped<IBotMessageHandler, DefaultLineBotMessageHandler>();
        services.AddScoped<MessageStrategyContext>();
        services.AddScoped<IMessageStrategy, AskWeatherStrategy>();
        services.AddScoped<IMessageStrategy, ReplyTextStrategy>();

        return services;
    }
}
