using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A canonical name DNS record.
/// </summary>
public sealed record class CnameRecordModel : DnsRecordModel
{
    /// <summary>
    /// The canonical name target.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.CNAME;
}
