using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A mail exchange DNS record.
/// </summary>
public sealed record class MxRecordModel : DnsRecordModel
{
    /// <summary>
    /// The mail server host name.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// The mail server priority.
    /// </summary>
    [JsonPropertyName("priority")]
    public short? Priority { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.MX;
}
