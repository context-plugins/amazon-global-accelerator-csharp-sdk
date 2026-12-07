using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record UpdateListenerResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Listener")]
    public Listener? Listener { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
