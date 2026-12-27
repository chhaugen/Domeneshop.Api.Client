using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A DNS Security Algorithm (DS) record.
/// </summary>
public sealed record class DsDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The DNSKEY key tag.
    /// </summary>
    [JsonPropertyName("tag")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Tag { get; init; }

    /// <summary>
    /// The DNSSEC signing algorithm.
    /// </summary>
    [JsonPropertyName("alg")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Alg { get; init; }

    /// <summary>
    /// The digest type.
    /// </summary>
    [JsonPropertyName("digest")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public int? Digest { get; init; }

    /// <summary>
    /// The digest data.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.DS;
}
