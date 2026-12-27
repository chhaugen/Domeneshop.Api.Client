using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// An IPv4 DNS record.
/// </summary>
public sealed record class ARecordModel : DnsRecordModel
{
    /// <summary>
    /// The IPv4 address.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.A;
}
