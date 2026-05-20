using Modules.LineBot.Dtos.Messages;

namespace Modules.LineBot.Services;

public interface IBotMessageHandler
{
    Task<LineBotResponseMessage> HandleTextMessageAsync(string message);
}
