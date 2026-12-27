using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client.Models;

/// <summary>
/// Response returned after creating a DNS record.
/// </summary>
/// <param name="Id">The new DNS record ID.</param>
public record AddDnsRecordResponseModel(
    [property: JsonPropertyName("id")] int Id);
