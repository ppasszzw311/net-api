using Modules.LineBot.Services.Strategies;

namespace Modules.LineBot.Services;

public class MessageStrategyContext
{
    private readonly IReadOnlyDictionary<string, IMessageStrategy> _strategies;

    public MessageStrategyContext(IEnumerable<IMessageStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(strategy => strategy.Trigger);
    }

    public async Task<string> HandleMessageAsync(string message)
    {
        if (_strategies.TryGetValue(message.Trim(), out var strategy))
        {
            return await strategy.ExecuteAsync(message);
        }

        return "抱歉，我不太懂您的意思。";
    }
}
