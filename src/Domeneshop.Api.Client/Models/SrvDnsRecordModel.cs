using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A service locator DNS record.
/// </summary>
public sealed record class SrvDnsRecordModel : DnsRecordModel
{
    /// <summary>
    /// The service host name.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// The service priority.
    /// </summary>
    [JsonPropertyName("priority")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public short? Priority { get; init; }

    /// <summary>
    /// The service weight.
    /// </summary>
    [JsonPropertyName("weight")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public short? Weight { get; init; }

    /// <summary>
    /// The service port.
    /// </summary>
    [JsonPropertyName("port")]
    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    public short? Port { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordType Type => RecordType.SRV;
}
