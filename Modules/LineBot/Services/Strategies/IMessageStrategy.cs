namespace Modules.LineBot.Services.Strategies;

public interface IMessageStrategy
{
    string Trigger { get; }
    Task<string> ExecuteAsync(string message);
}
