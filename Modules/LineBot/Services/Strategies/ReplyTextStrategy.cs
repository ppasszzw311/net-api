namespace Modules.LineBot.Services.Strategies;

public class ReplyTextStrategy : IMessageStrategy
{
    public string Trigger => "記事本";

    public Task<string> ExecuteAsync(string message)
    {
        return Task.FromResult("回應你的內容");
    }
}
