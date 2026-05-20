using Microsoft.AspNetCore.Mvc;
using Modules.LineBot.Dtos.Messages;
using Modules.LineBot.Dtos.Webhook;
using Modules.LineBot.Services;
using System.Net.Http.Json;

namespace Modules.LineBot.Controllers;

[ApiController]
[Route("[controller]")]
public class LineBotController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IBotMessageHandler _messageHandler;

    public LineBotController(IHttpClientFactory httpClientFactory, IBotMessageHandler messageHandler)
    {
        _httpClientFactory = httpClientFactory;
        _messageHandler = messageHandler;
    }

    [HttpPost]
    public async Task<IActionResult> Post(WebhookRequestBody request)
    {
        var result = new LineBotResponse();

        foreach (var item in request.Events)
        {
            if (item.Type != "message" || item.Message?.Type != MessageType.Text || string.IsNullOrWhiteSpace(item.ReplyToken))
            {
                continue;
            }

            var requestText = item.Message.Text ?? string.Empty;
            result.Messages.Add(await _messageHandler.HandleTextMessageAsync(requestText));
            result.ReplyToken = item.ReplyToken;
        }

        if (result.Messages.Count == 0)
        {
            return Ok(result);
        }

        var payload = new
        {
            replyToken = result.ReplyToken,
            messages = result.Messages.Select(message => new
            {
                type = message.Type,
                text = message.Text
            })
        };

        var client = _httpClientFactory.CreateClient(LineBotModule.HttpClientName);
        var response = await client.PostAsJsonAsync("", payload);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            return StatusCode((int)response.StatusCode, errorContent);
        }

        return Ok(result);
    }
}
