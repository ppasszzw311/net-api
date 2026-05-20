namespace Modules.LineBot.Dtos.Messages;

public class LineBotResponse
{
    public string ReplyToken { get; set; } = string.Empty;
    public List<LineBotResponseMessage> Messages { get; set; } = [];
}

public class LineBotResponseMessage
{
    public string Type { get; set; } = MessageType.Text;
    public string Text { get; set; } = string.Empty;
}
