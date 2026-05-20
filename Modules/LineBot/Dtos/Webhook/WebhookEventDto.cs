namespace Modules.LineBot.Dtos.Webhook;

public class WebhookEventDto
{
    public string Type { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public long Timestamp { get; set; }
    public SourceDto? Source { get; set; }
    public string WebhookEventId { get; set; } = string.Empty;
    public DeliveryContextDto? DeliveryContext { get; set; }
    public string? ReplyToken { get; set; }
    public MessageEventDto? Message { get; set; }
    public UnsendEventObjectDto? Unsend { get; set; }
}

public class SourceDto
{
    public string Type { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? GroupId { get; set; }
    public string? RoomId { get; set; }
}

public class DeliveryContextDto
{
    public bool IsRedelivery { get; set; }
}

public class MessageEventDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? Text { get; set; }
    public List<TextMessageEventEmojiDto>? Emojis { get; set; }
    public TextMessageEventMentionDto? Mention { get; set; }
    public ContentProviderDto? ContentProvider { get; set; }
    public ImageMessageEventImageSetDto? ImageSet { get; set; }
    public int? Duration { get; set; }
    public string? FileName { get; set; }
    public int? FileSize { get; set; }
    public string? Title { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class TextMessageEventEmojiDto
{
    public int Index { get; set; }
    public int Length { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public string EmojiId { get; set; } = string.Empty;
}

public class TextMessageEventMentionDto
{
    public List<TextMessageEventMentioneeDto> Mentionees { get; set; } = [];
}

public class TextMessageEventMentioneeDto
{
    public int Index { get; set; }
    public int Length { get; set; }
    public string UserId { get; set; } = string.Empty;
}

public class ContentProviderDto
{
    public string Type { get; set; } = string.Empty;
    public string? OriginalContentUrl { get; set; }
    public string? PreviewImageUrl { get; set; }
}

public class ImageMessageEventImageSetDto
{
    public string Id { get; set; } = string.Empty;
    public string Index { get; set; } = string.Empty;
    public string Total { get; set; } = string.Empty;
}

public class UnsendEventObjectDto
{
    public string MessageId { get; set; } = string.Empty;
}
