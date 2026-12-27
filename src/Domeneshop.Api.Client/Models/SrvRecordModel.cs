using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A service locator DNS record.
/// </summary>
public sealed record class SrvRecordModel : DnsRecordModel
{
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    [JsonPropertyName("priority")]
    public short? Priority { get; init; }

    [JsonPropertyName("weight")]
    public short? Weight { get; init; }

    [JsonPropertyName("port")]
    public short? Port { get; init; }

    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.SRV;
}
