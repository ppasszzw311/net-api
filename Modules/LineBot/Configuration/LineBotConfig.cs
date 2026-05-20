namespace Modules.LineBot.Configuration;

public class LineBotConfig
{
    public string ChannelAccessToken { get; }
    public string ChannelSecret { get; }

    public LineBotConfig()
    {
        ChannelAccessToken = Environment.GetEnvironmentVariable("LINE_BOT_CHANNEL_ACCESS_TOKEN")
            ?? throw new ArgumentNullException(nameof(ChannelAccessToken), "LINE_BOT_CHANNEL_ACCESS_TOKEN is not set");

        ChannelSecret = Environment.GetEnvironmentVariable("LINE_BOT_CHANNEL_SECRET")
            ?? throw new ArgumentNullException(nameof(ChannelSecret), "LINE_BOT_CHANNEL_SECRET is not set");
    }
}
