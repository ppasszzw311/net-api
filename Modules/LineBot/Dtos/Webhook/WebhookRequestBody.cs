namespace Modules.LineBot.Dtos.Webhook;

public class WebhookRequestBody
{
    public string? Destination { get; set; }
    public List<WebhookEventDto> Events { get; set; } = [];
}
