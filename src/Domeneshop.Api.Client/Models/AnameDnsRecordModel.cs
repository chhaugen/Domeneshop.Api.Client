using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An alias DNS record.
/// </summary>
public sealed record class AnameDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The alias target.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.ANAME;
}
