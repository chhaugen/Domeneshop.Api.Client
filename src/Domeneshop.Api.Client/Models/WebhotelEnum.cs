using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Web-hosting service tiers.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<WebhotelEnum>))]
public enum WebhotelEnum
{
    /// <summary>No web-hosting service.</summary>
    [JsonStringEnumMemberName("none")]
    None,

    /// <summary>The medium web-hosting tier.</summary>
    [JsonStringEnumMemberName("webmedium")]
    WebMedium,

    /// <summary>The small web-hosting tier.</summary>
    [JsonStringEnumMemberName("websmall")]
    WebSmall,

    /// <summary>The large web-hosting tier.</summary>
    [JsonStringEnumMemberName("weblarge")]
    WebLarge,

    /// <summary>The extra-large web-hosting tier.</summary>
    [JsonStringEnumMemberName("webxlarge")]
    WebXLarge,
}
