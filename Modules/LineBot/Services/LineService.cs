using System.Text;
using System.Text.Json;

namespace Modules.LineBot.Services;

public class LineService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LineService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task SendPushMessage(string toUserId, string message)
    {
        var client = _httpClientFactory.CreateClient(LineBotModule.HttpClientName);

        var payload = new
        {
            to = toUserId,
            messages = new[]
            {
                new { type = "text", text = message }
            }
        };

        using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        using var response = await client.PostAsync("https://api.line.me/v2/bot/message/push", content);

        response.EnsureSuccessStatusCode();
    }
}
