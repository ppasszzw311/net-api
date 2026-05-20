using Modules.LineBot.Dtos.Messages;

namespace Modules.LineBot.Services;

public class DefaultLineBotMessageHandler : IBotMessageHandler
{
    private readonly MessageStrategyContext _strategyContext;

    public DefaultLineBotMessageHandler(MessageStrategyContext strategyContext)
    {
        _strategyContext = strategyContext;
    }

    public async Task<LineBotResponseMessage> HandleTextMessageAsync(string message)
    {
        var replyText = await _strategyContext.HandleMessageAsync(message);

        return new LineBotResponseMessage
        {
            Type = MessageType.Text,
            Text = replyText
        };
    }
}
