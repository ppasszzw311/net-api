namespace Modules.LineBot.Services.Strategies;

public class AskWeatherStrategy : IMessageStrategy
{
    public string Trigger => "精打細算";

    public Task<string> ExecuteAsync(string message)
    {
        return Task.FromResult("這是天氣查詢的回應");
    }
}
