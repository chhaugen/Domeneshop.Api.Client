using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An HTTPS service binding DNS record.
/// </summary>
public sealed record class HttpsDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The HTTPS service priority.
    /// </summary>
    [JsonPropertyName("priority")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Priority { get; init; }

    /// <summary>
    /// The HTTPS target and service parameters.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// The validation status returned by the API.
    /// </summary>
    [JsonPropertyName("validated")]
    public int? Validated { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.HTTPS;
}
