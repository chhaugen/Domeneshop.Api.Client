using Chhaugen.Domeneshop.Api.Client.Models;
using Refit;

namespace Chhaugen.Domeneshop.Api.Client;

/// <summary>
/// These endpoints allow you to list, create and delete DNS records for any domain that has
/// active DNS service.
/// </summary>
public interface IDnsEndpoints
{
    /// <summary>
    /// List DNS records
    /// </summary>
    /// <param name="domainId">The domain ID.</param>
    /// <param name="host" example="www">Only return records whose `host` field matches this string</param>
    /// <param name="type" example="A">Only return records whose `type` field matches this string</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Get($"/domains/{{{nameof(domainId)}}}/dns")]
    Task<IReadOnlyList<DnsRecordModel>> ListDnsRecordsAsync(int domainId, string? host = null, RecordTypeEnum? type = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Add DNS record and expose the full HTTP response, including the Location header.
    /// </summary>
    /// <param name="domainId">The domain ID.</param>
    /// <param name="record">The DNS record to add or update.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Post($"/domains/{{{nameof(domainId)}}}/dns")]
    Task<ApiResponse<AddDnsRecordResponseModel>> AddDnsRecordAsync(int domainId, DnsRecordModel record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a DNS record by ID.
    /// </summary>
    /// <param name="domainId">The domain ID.</param>
    /// <param name="recordId">The DNS record ID.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Get($"/domains/{{{nameof(domainId)}}}/dns/{{{nameof(recordId)}}}")]
    Task<DnsRecordModel> FindDnsRecordByIdAsync(int domainId, int recordId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a DNS record.
    /// </summary>
    /// <param name="domainId">The domain ID.</param>
    /// <param name="recordId">The DNS record ID.</param>
    /// <param name="record">The DNS record to add or update.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>A completed task when the update succeeds.</returns>
    [Put($"/domains/{{{nameof(domainId)}}}/dns/{{{nameof(recordId)}}}")]
    Task UpdateDnsRecordByIdAsync(int domainId, int recordId, DnsRecordModel record, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a DNS record by ID.
    /// </summary>
    /// <param name="domainId">The domain ID.</param>
    /// <param name="recordId">The DNS record ID.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Delete($"/domains/{{{nameof(domainId)}}}/dns/{{{nameof(recordId)}}}")]
    Task DeleteDnsRecordByIdAsync(int domainId, int recordId, CancellationToken cancellationToken = default);
}
