using Newtonsoft.Json;

namespace Modules.LineBot.Dtos.Messages;

public class FlexMessage
{
    [JsonProperty("type")]
    public string Type { get; set; } = "flex";

    [JsonProperty("altText")]
    public string AltText { get; set; } = string.Empty;

    [JsonProperty("contents")]
    public BubbleContainer Contents { get; set; } = new();
}

public class BubbleContainer
{
    [JsonProperty("type")]
    public string Type { get; set; } = "bubble";

    [JsonProperty("size", NullValueHandling = NullValueHandling.Ignore)]
    public string? Size { get; set; }

    [JsonProperty("header", NullValueHandling = NullValueHandling.Ignore)]
    public BoxComponent? Header { get; set; }

    [JsonProperty("body", NullValueHandling = NullValueHandling.Ignore)]
    public BoxComponent? Body { get; set; }
}

public class BoxComponent
{
    [JsonProperty("type")]
    public string Type { get; set; } = "box";

    [JsonProperty("layout")]
    public string Layout { get; set; } = "vertical";

    [JsonProperty("spacing", NullValueHandling = NullValueHandling.Ignore)]
    public string? Spacing { get; set; }

    [JsonProperty("contents")]
    public List<TextComponent> Contents { get; set; } = [];
}

public class TextComponent
{
    [JsonProperty("type")]
    public string Type { get; set; } = "text";

    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;

    [JsonProperty("size", NullValueHandling = NullValueHandling.Ignore)]
    public string? Size { get; set; }

    [JsonProperty("weight", NullValueHandling = NullValueHandling.Ignore)]
    public string? Weight { get; set; }

    [JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)]
    public string? Color { get; set; }
}
