using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// A text DNS record.
/// </summary>
public sealed record class TxtRecordModel : DnsRecordModel
{
    /// <summary>
    /// The text value.
    /// </summary>
    [JsonPropertyName("data")]
    public string? Data { get; init; }

    /// <summary>
    /// Gets the DNS record type.
    /// </summary>
    [JsonIgnore]
    public override RecordTypeEnum Type => RecordTypeEnum.TXT;
}
