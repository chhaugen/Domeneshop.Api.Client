using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A canonical name DNS record.
/// </summary>
public sealed record class CnameRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.CNAME;
}
