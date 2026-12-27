using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A certification authority authorization DNS record.
/// </summary>
public sealed record class CaaDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The CAA flags. The API values are "0" and "128".
    /// </summary>
    [JsonPropertyName("flags")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Flags { get; init; }

    /// <summary>
    /// The CAA property tag: "0" for issue, "1" for issuewild, or "2" for iodef.
    /// </summary>
    [JsonPropertyName("tag")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Tag { get; init; }

    /// <summary>
    /// The CAA property value.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.CAA;
}
