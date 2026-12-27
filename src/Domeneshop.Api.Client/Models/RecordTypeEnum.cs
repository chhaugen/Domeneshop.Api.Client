using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// DNS record types.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<RecordTypeEnum>))]
public enum RecordTypeEnum
{
    /// <summary>An IPv4 address record.</summary>
    [JsonStringEnumMemberName("A")]
    A,

    /// <summary>An IPv6 address record.</summary>
    [JsonStringEnumMemberName("AAAA")]
    AAAA,

    /// <summary>A canonical name record.</summary>
    [JsonStringEnumMemberName("CNAME")]
    CNAME,

    /// <summary>A mail exchange record.</summary>
    [JsonStringEnumMemberName("MX")]
    MX,

    /// <summary>A service locator record.</summary>
    [JsonStringEnumMemberName("SRV")]
    SRV,

    /// <summary>A certificate association record.</summary>
    [JsonStringEnumMemberName("TLSA")]
    TLSA,

    /// <summary>A text record.</summary>
    [JsonStringEnumMemberName("TXT")]
    TXT,

}
