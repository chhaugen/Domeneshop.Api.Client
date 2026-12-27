using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A text DNS record.
/// </summary>
public sealed record class TxtRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.TXT;
}
