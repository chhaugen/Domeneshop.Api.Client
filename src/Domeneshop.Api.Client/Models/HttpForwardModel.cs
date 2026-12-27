using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An HTTP forward for a domain.
/// </summary>
/// <param name="Host">The forward host or subdomain.</param>
/// <param name="Frame">Whether the forward uses framing.</param>
/// <param name="Url">The destination URL.</param>
public record HttpForwardModel(
    [property: JsonPropertyName("host")]
    string? Host = null,

    [property: JsonPropertyName("frame")]
    bool? Frame = null,

    [property: JsonPropertyName("url")]
    string? Url = null
    );
