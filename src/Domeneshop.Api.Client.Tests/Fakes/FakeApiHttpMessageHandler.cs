using Chhaugen.Domeneshop.Api.Client.Models;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Chhaugen.Domeneshop.Api.Client.Tests.Fakes;

public sealed partial class FakeApiHttpMessageHandler : HttpMessageHandler
{
    [GeneratedRegex(@"/domains/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _domainsPath { get; }

    [GeneratedRegex(@"/domains/(?<domainId>\d+)/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _domainPath { get; }

    [GeneratedRegex(@"/domains/(?<domainId>\d+)/forwards/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _forwardsPath { get; }

    [GeneratedRegex(@"/domains/(?<domainId>\d+)/forwards/(?<host>[^/]+)/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _forwardPath { get; }

    [GeneratedRegex(@"/invoices/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _invoicesPath { get; }

    [GeneratedRegex(@"/invoices/(?<invoiceId>\d+)/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _invoicePath { get; }

    [GeneratedRegex(@"/dyndns/update/?$", RegexOptions.Compiled | RegexOptions.CultureInvariant)]
    private static partial Regex _ddnsPath { get; }

    private readonly List<DomainModel> _domains = new()
    {
        new DomainModel
        {
            Id = 1,
            Domain = "example.com",
            Status = Status.Active,
            Renew = true,
            Registrant = "Test Registrant",
            Nameservers = new[] { "ns1.hyp.net", "ns2.hyp.net" },
            Services = new DomainServicesModel
            {
                Registrar = true,
                Dns = true,
                Email = true,
                Webhotel = Webhotel.None
            }
        },
        new DomainModel
        {
            Id = 2,
            Domain = "example.no",
            Status = Status.Expired,
            Renew = false,
            Registrant = "Another Registrant",
            Nameservers = new[] { "ns1.hyp.net", "ns2.hyp.net" },
            Services = new DomainServicesModel
            {
                Registrar = true,
                Dns = true,
                Email = false,
                Webhotel = Webhotel.WebSmall
            }
        }
    };

    private readonly Dictionary<(int DomainId, string Host), HttpForwardModel> _forwards = new();

    private readonly Dictionary<int, InvoiceModel> _invoices = new()
    {
        [1001] = new InvoiceModel
        {
            Id = 1001,
            Type = InvoiceType.Invoice,
            Amount = 12000,
            Currency = InvoiceCurrency.NOK,
            Status = InvoiceStatus.Unpaid,
            DueDate = new DateOnly(2026, 2, 1),
            IssuedDate = new DateOnly(2026, 1, 15),
            Url = "https://www.domeneshop.no/invoice?nr=1001"
        },
        [1002] = new InvoiceModel
        {
            Id = 1002,
            Type = InvoiceType.CreditNode,
            Amount = -1200,
            Currency = InvoiceCurrency.NOK,
            Status = InvoiceStatus.Settled,
            IssuedDate = new DateOnly(2026, 1, 20),
            PaidDate = new DateOnly(2026, 1, 21),
            Url = "https://www.domeneshop.no/invoice?nr=1002"
        }
    };

    public FakeApiHttpMessageHandler()
    {
        _forwards[(1, "www")] = new HttpForwardModel
        {
            Host = "www",
            Url = "https://www.example.com",
            Frame = false
        };
    }

    public int DdnsRequestCount { get; private set; }

    public string? LastHostname { get; private set; }

    public string? LastMyIp { get; private set; }

    public Uri? LastRequestUri { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        LastRequestUri = request.RequestUri;
        var path = request.RequestUri?.AbsolutePath ?? string.Empty;

        if (_domainsPath.IsMatch(path) && request.Method == HttpMethod.Get)
            return ListDomains(request.RequestUri?.Query);

        var domainMatch = _domainPath.Match(path);
        if (domainMatch.Success && request.Method == HttpMethod.Get)
        {
            var domainId = int.Parse(domainMatch.Groups["domainId"].Value, CultureInfo.InvariantCulture);
            return GetDomain(domainId);
        }

        var forwardsMatch = _forwardsPath.Match(path);
        if (forwardsMatch.Success)
        {
            var domainId = int.Parse(forwardsMatch.Groups["domainId"].Value, CultureInfo.InvariantCulture);

            if (request.Method == HttpMethod.Get)
                return ListForwards(domainId);

            if (request.Method == HttpMethod.Post)
                return await AddForward(domainId, request, cancellationToken);
        }

        var forwardMatch = _forwardPath.Match(path);
        if (forwardMatch.Success)
        {
            var domainId = int.Parse(forwardMatch.Groups["domainId"].Value, CultureInfo.InvariantCulture);
            var host = Uri.UnescapeDataString(forwardMatch.Groups["host"].Value);

            if (request.Method == HttpMethod.Get)
                return GetForward(domainId, host);

            if (request.Method == HttpMethod.Put)
                return await UpdateForward(domainId, host, request, cancellationToken);

            if (request.Method == HttpMethod.Delete)
                return DeleteForward(domainId, host);
        }

        if (_invoicesPath.IsMatch(path) && request.Method == HttpMethod.Get)
            return ListInvoices(request.RequestUri?.Query);

        var invoiceMatch = _invoicePath.Match(path);
        if (invoiceMatch.Success && request.Method == HttpMethod.Get)
        {
            var invoiceId = int.Parse(invoiceMatch.Groups["invoiceId"].Value, CultureInfo.InvariantCulture);
            return GetInvoice(invoiceId);
        }

        if (_ddnsPath.IsMatch(path) && request.Method == HttpMethod.Get)
            return UpdateDdns(request.RequestUri?.Query);

        return new HttpResponseMessage(HttpStatusCode.NotFound);
    }

    private HttpResponseMessage ListDomains(string? query)
    {
        var parameters = ParseQuery(query);
        parameters.TryGetValue("domain", out var filter);

        IReadOnlyList<DomainModel> domains = _domains
            .Where(domain => filter is null ||
                domain.Domain?.Contains(filter, StringComparison.OrdinalIgnoreCase) == true)
            .OrderBy(domain => domain.Id)
            .ToArray();

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(domains, typeof(IReadOnlyList<DomainModel>)));
    }

    private HttpResponseMessage GetDomain(int domainId)
    {
        var domain = _domains.FirstOrDefault(domain => domain.Id == domainId);
        return domain is null
            ? new HttpResponseMessage(HttpStatusCode.NotFound)
            : JsonResponse(HttpStatusCode.OK, Serialize(domain, typeof(DomainModel)));
    }

    private HttpResponseMessage ListForwards(int domainId)
    {
        IReadOnlyList<HttpForwardModel> forwards = _forwards
            .Where(entry => entry.Key.DomainId == domainId)
            .Select(entry => entry.Value)
            .OrderBy(forward => forward.Host)
            .ToArray();

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(forwards, typeof(IReadOnlyList<HttpForwardModel>)));
    }

    private async Task<HttpResponseMessage> AddForward(
        int domainId,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Content is null)
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var body = await request.Content.ReadAsStringAsync(cancellationToken);
        var forward = DeserializeForward(body);

        if (forward is null || string.IsNullOrWhiteSpace(forward.Host))
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var host = NormalizeHost(forward.Host);
        var key = (domainId, host);
        if (_forwards.ContainsKey(key))
            return new HttpResponseMessage(HttpStatusCode.Conflict);

        _forwards[key] = forward with { Host = host };
        return new HttpResponseMessage(HttpStatusCode.Created);
    }

    private HttpResponseMessage GetForward(int domainId, string host)
    {
        if (!_forwards.TryGetValue((domainId, NormalizeHost(host)), out var forward))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(forward, typeof(HttpForwardModel)));
    }

    private async Task<HttpResponseMessage> UpdateForward(
        int domainId,
        string host,
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var key = (domainId, NormalizeHost(host));
        if (!_forwards.ContainsKey(key) || request.Content is null)
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        var body = await request.Content.ReadAsStringAsync(cancellationToken);
        var forward = DeserializeForward(body);

        if (forward is null)
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        if (!string.IsNullOrWhiteSpace(forward.Host) &&
            NormalizeHost(forward.Host) != NormalizeHost(host))
        {
            return new HttpResponseMessage(HttpStatusCode.PreconditionFailed);
        }

        var updated = forward with { Host = host };
        _forwards[key] = updated;
        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    private HttpResponseMessage DeleteForward(int domainId, string host)
    {
        if (!_forwards.Remove((domainId, NormalizeHost(host))))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    private HttpResponseMessage ListInvoices(string? query)
    {
        var parameters = ParseQuery(query);
        parameters.TryGetValue("status", out var status);

        IReadOnlyList<InvoiceModel> invoices = _invoices.Values
            .Where(invoice => status is null ||
                string.Equals(invoice.Status.ToString(), status, StringComparison.OrdinalIgnoreCase))
            .OrderBy(invoice => invoice.Id)
            .ToArray();

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(invoices, typeof(IReadOnlyList<InvoiceModel>)));
    }

    private HttpResponseMessage GetInvoice(int invoiceId)
    {
        if (!_invoices.TryGetValue(invoiceId, out var invoice))
            return new HttpResponseMessage(HttpStatusCode.NotFound);

        return JsonResponse(
            HttpStatusCode.OK,
            Serialize(invoice, typeof(InvoiceModel)));
    }

    private HttpResponseMessage UpdateDdns(string? query)
    {
        var parameters = ParseQuery(query);
        if (!parameters.TryGetValue("hostname", out var hostname) ||
            string.IsNullOrWhiteSpace(hostname))
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }

        parameters.TryGetValue("myip", out var myIp);
        LastHostname = hostname;
        LastMyIp = myIp;
        DdnsRequestCount++;
        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    private static HttpForwardModel? DeserializeForward(string json) =>
        JsonSerializer.Deserialize(
            json,
            typeof(HttpForwardModel),
            DomeneshopJsonSerializerContext.Default) as HttpForwardModel;

    private static string Serialize(object value, Type type) =>
        JsonSerializer.Serialize(value, type, DomeneshopJsonSerializerContext.Default);

    private static HttpResponseMessage JsonResponse(HttpStatusCode statusCode, string json) =>
        new(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private static string NormalizeHost(string host) =>
        Uri.UnescapeDataString(host).ToLowerInvariant();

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