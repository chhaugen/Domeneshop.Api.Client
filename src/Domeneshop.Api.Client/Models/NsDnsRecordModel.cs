using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A name server DNS record.
/// </summary>
public sealed record class NsDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The name server host name.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.NS;
}
