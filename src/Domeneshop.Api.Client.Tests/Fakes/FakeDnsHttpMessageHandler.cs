using Chhaugen.Domeneshop.Api.Client.Models;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Chhaugen.Domeneshop.Api.Client.Tests.Fakes;

internal sealed partial class FakeDnsHttpMessageHandler : HttpMessageHandler
{
    [GeneratedRegex(@"/domains/(?<domainId>\d+)/dns/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _collectionPath { get; }

    [GeneratedRegex(@"/domains/(?<domainId>\d+)/dns/(?<recordId>\d+)/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _itemPath { get; }

    private readonly Dictionary<(int DomainId, int RecordId), DnsRecordModel> _records = new();
    private int _nextId = 1;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var path = request.RequestUri?.AbsolutePath ?? string.Empty;
        var collectionMatch = _collectionPath.Match(path);

        if (collectionMatch.Success)
        {
            var domainId = int.Parse(collectionMatch.Groups["domainId"].Value, CultureInfo.InvariantCulture);

            if (request.Method == HttpMethod.Get)
                return ListRecords(domainId, request.RequestUri?.Query);

            if (request.Method == HttpMethod.Post)
                return await AddRecord(domainId, request, cancellationToken);
        }

        var itemMatch = _itemPath.Match(path);

        if (itemMatch.Success)
        {
            var domainId = int.Parse(itemMatch.Groups["domainId"].Value, CultureInfo.InvariantCulture);
            var recordId = int.Parse(itemMatch.Groups["recordId"].Value, CultureInfo.InvariantCulture);

            if (request.Method == HttpMethod.Get)
                return GetRecord(domainId, recordId);

            if (request.Method == HttpMethod.Put)
                return await UpdateRecord(domainId, recordId, request, cancellationToken);

            if (request.Method == HttpMethod.Delete)
                return DeleteRecord(domainId, recordId);
        }

        return new HttpResponseMessage(HttpStatusCode.NotFound);
    }

    private async Task<HttpResponseMessage> AddRecord(
        int domainId,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Content is null)
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var body = await request.Content.ReadAsStringAsync(cancellationToken);
        var record = DeserializeRecord(body);

        if (record is null)
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var recordId = _nextId++;
        _records[(domainId, recordId)] = record with { Id = recordId };

        var response = JsonResponse(
            HttpStatusCode.Created,
            Serialize(
                new AddDnsRecordResponseModel(recordId),
                typeof(AddDnsRecordResponseModel)));

        response.Headers.Location = new Uri(
            $"https://api.domeneshop.no/v0/domains/{domainId}/dns/{recordId}");
        return response;
    }

    private HttpResponseMessage ListRecords(int domainId, string? query)
    {
        var parameters = ParseQuery(query);
        parameters.TryGetValue("host", out var host);
        parameters.TryGetValue("type", out var type);

        IReadOnlyList<DnsRecordModel> records = _records
            .Where(entry => entry.Key.DomainId == domainId)
            .Select(entry => entry.Value)
            .Where(record => host is null || record.Host == host)
            .Where(record => type is null ||
                string.Equals(record.Type.ToString(), type, StringComparison.OrdinalIgnoreCase))
            .OrderBy(record => record.Id)
            .ToArray();

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(records, typeof(IReadOnlyList<DnsRecordModel>)));
    }

    private HttpResponseMessage GetRecord(int domainId, int recordId)
    {
        if (!_records.TryGetValue((domainId, recordId), out var record))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(record, typeof(DnsRecordModel)));
    }

    private async Task<HttpResponseMessage> UpdateRecord(
        int domainId,
        int recordId,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var key = (domainId, recordId);
        if (!_records.ContainsKey(key) || request.Content is null)
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        var body = await request.Content.ReadAsStringAsync(cancellationToken);
        var record = DeserializeRecord(body);

        if (record is null)
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        _records[key] = record with { Id = recordId };
        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    private HttpResponseMessage DeleteRecord(int domainId, int recordId)
    {
        if (!_records.Remove((domainId, recordId)))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    private static DnsRecordModel? DeserializeRecord(string json) =>
        JsonSerializer.Deserialize(
            json,
            typeof(DnsRecordModel),
            DomeneshopJsonSerializerContext.Default) as DnsRecordModel;

    private static string Serialize(object value, Type type) =>
        JsonSerializer.Serialize(value, type, DomeneshopJsonSerializerContext.Default);

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private static Dictionary<string, string> ParseQuery(string? query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(query))
            return result;

        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            var key = separator < 0 ? pair : pair[..separator];
            var value = separator < 0 ? string.Empty : pair[(separator + 1)..];

            result[Uri.UnescapeDataString(key.Replace("+", " "))] =
                Uri.UnescapeDataString(value.Replace("+", " "));
        }

        return result;
    }
}