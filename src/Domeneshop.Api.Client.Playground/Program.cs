using Chhaugen.Domeneshop.Api.Client.Models;
using Microsoft.Extensions.Configuration;
using Refit;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Console;

namespace Chhaugen.Domeneshop.Api.Client.Playground;

internal sealed class Program
{
    private static readonly JsonSerializerOptions _jsonSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
    };

    private static readonly JsonSerializerContext _jsonSerializerContext =
        new DomeneshopJsonSerializerContext(_jsonSerializerOptions);

    static async Task<int> Main(string[] args)
    {
        try
        {
            await RunAsync(args);
            return 0;
        }
        catch (Exception exception)
        {
            WriteLine($"Playground failed: {exception.Message}");
            return 1;
        }
    }

    private static async Task RunAsync(string[] args)
    {
        if (args.Length == 1 || args.Length > 3)
        {
            throw new ArgumentException(
                "Usage: dotnet run --project src/Domeneshop.Api.Client.Playground -- <token> <secret> [domain-id]");
        }

        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(Program).Assembly, optional: true)
            .AddEnvironmentVariables()
            .Build();

        var token = args.Length >= 1 ? args[0] : configuration["Domeneshop:Token"];
        var secret = args.Length >= 2 ? args[1] : configuration["Domeneshop:Secret"];
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(secret))
        {
            throw new InvalidOperationException(
                "Provide a token and secret as arguments or through Domeneshop:Token and Domeneshop:Secret.");
        }

        int? requestedDomainId = null;
        var domainIdValue = args.Length == 3
            ? args[2]
            : configuration["Domeneshop:DomainId"];
        if (!string.IsNullOrWhiteSpace(domainIdValue))
        {
            if (!int.TryParse(domainIdValue, out var parsedDomainId) || parsedDomainId <= 0)
            {
                throw new InvalidOperationException("The domain ID must be a positive integer.");
            }

            requestedDomainId = parsedDomainId;
        }

        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api.domeneshop.no/v0/"),
            DefaultRequestHeaders =
            {
                Authorization = new AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(Encoding.UTF8.GetBytes($"{token}:{secret}")))
            }
        };

        var api = RestService.ForGenerated<IDomeneshopEndpoints>(
            httpClient,
            DomeneshopJsonSerializerContext.Default);

        var domains = await api.ListDomainsAsync();
        WriteJson(domains);

        DomainModel domain;
        if (requestedDomainId is int domainId)
        {
            domain = await api.FindDomainByIdAsync(domainId);
        }
        else
        {
            domain = domains.FirstOrDefault(candidate => candidate.Services?.Dns == true)
                ?? throw new InvalidOperationException(
                    "No DNS-enabled domain was found. Specify a domain ID as the third argument.");
        }

        WriteJson(domain);
        Require(domain.Services?.Dns == true, "The selected domain must have DNS service enabled.");
        var domainName = domain.Domain ?? throw new InvalidOperationException(
            "The selected domain did not include a domain name.");
        if (string.IsNullOrWhiteSpace(domainName))
        {
            throw new InvalidOperationException("The selected domain did not include a domain name.");
        }

        var state = new SmokeTestState(domainName);
        try
        {
            await RunFeaturesAsync(api, domain, domainName, state);
        }
        catch (Exception ex)
        {
            try
            {
                await CleanupAsync(api, domain.Id, state);
            }
            catch (Exception cleanupException)
            {
                WriteLine($"Cleanup also failed: {cleanupException.Message}");
            }
            if (ex is ApiException apiException)
            {
                WriteLine("Content:");
                WriteLine(apiException.Content);
                WriteLine("ContentHeaders:");
                WriteLine(apiException.ContentHeaders);
            }
            WriteLine(ex);
            throw;
        }

        await CleanupAsync(api, domain.Id, state);
        WriteLine("Playground completed successfully; all test resources were removed.");
    }

    private static async Task RunFeaturesAsync(
        IDomeneshopEndpoints api,
        DomainModel domain,
        string domainName,
        SmokeTestState state)
    {
        await TestDomainsAsync(api, domain.Id, domainName);
        await TestInvoicesAsync(api);
        await TestDnsAsync(api, domain.Id, state);
        await TestForwardsAsync(api, domain.Id, state);
        await TestDdnsAsync(api, domain.Id, state);
    }

    private static async Task TestDomainsAsync(
        IDomeneshopEndpoints api,
        int domainId,
        string domainName)
    {
        var domains = await api.ListDomainsAsync();
        WriteJson(domains);

        var filteredDomains = await api.ListDomainsAsync(domain: domainName);
        Require(
            filteredDomains.Any(candidate => candidate.Id == domainId),
            "The domain filter did not return the selected domain.");

        var foundDomain = await api.FindDomainByIdAsync(domainId);
        Require(
            foundDomain.Id == domainId && foundDomain.Domain == domainName,
            "FindDomainByIdAsync returned an unexpected domain.");
        WriteJson(foundDomain);
        WriteLine("Domain read operations passed.");
    }

    private static async Task TestInvoicesAsync(IDomeneshopEndpoints api)
    {
        var invoices = await api.ListInvoicesAsync();
        WriteJson(invoices);

        foreach (var status in new[] { InvoiceStatus.Paid, InvoiceStatus.Unpaid, InvoiceStatus.Settled })
        {
            var filtered = await api.ListInvoicesAsync(status);
            Require(
                filtered.All(invoice => invoice.Status == status),
                $"The invoice filter returned an unexpected status for {status}.");
            WriteJson(filtered);
        }

        if (invoices.Count == 0)
        {
            WriteLine("No invoices were returned; invoice lookup was skipped.");
            return;
        }

        var invoice = await api.FindInvoiceByInvoiceNumberAsync(invoices[0].Id);
        Require(invoice.Id == invoices[0].Id, "FindInvoiceByInvoiceNumberAsync returned an unexpected invoice.");
        WriteJson(invoice);
        WriteLine("Invoice read operations passed.");
    }

    private static async Task TestDnsAsync(
        IDomeneshopEndpoints api,
        int domainId,
        SmokeTestState state)
    {
        var existing = await api.ListDnsRecordsAsync(domainId, host: state.DnsHost);
        Require(existing.Count == 0, $"The test DNS host {state.DnsHost} already exists.");

        // Add the host before creating it so a partially completed request is still cleaned up.
        state.DnsHostsToCleanup.Add(state.DnsHost);

        var newRecord = new ADnsRecordModel
        {
            Host = state.DnsHost,
            TimeToLiveSeconds = 60,
            Data = "192.0.2.1"
        };
        WriteJson<DnsRecordModel>(newRecord);

        int recordId;
        using (var response = await api.AddDnsRecordAsync(domainId, newRecord))
        {
            await response.EnsureSuccessStatusCodeAsync();
            var content = response.Content
                ?? throw new InvalidOperationException("The DNS creation response did not contain a body.");
            Require(content.Id > 0, "The DNS creation response contained an invalid ID.");
            Require(response.Headers?.Location is not null, "The DNS creation response had no Location header.");
            recordId = content.Id;
            WriteJson(content);
            WriteLine($"Location: {response.Headers?.Location}");
        }

        var found = await api.FindDnsRecordByIdAsync(domainId, recordId);
        if (found is not ADnsRecordModel aRecord)
        {
            throw new InvalidOperationException("The created DNS record was not an A record.");
        }

        Require(
            aRecord.Host == state.DnsHost && aRecord.Data == "192.0.2.1",
            "The created DNS record had unexpected values.");

        var filtered = await api.ListDnsRecordsAsync(
            domainId,
            host: state.DnsHost,
            type: RecordType.A);
        Require(
            filtered.Count == 1 && filtered[0].Id == recordId,
            "The DNS list filters did not return the created record.");

        await api.UpdateDnsRecordByIdAsync(
            domainId,
            recordId,
            aRecord with { Data = "192.0.2.2", TimeToLiveSeconds = 120 });

        var updated = await api.FindDnsRecordByIdAsync(domainId, recordId);
        if (updated is not ADnsRecordModel updatedARecord)
        {
            throw new InvalidOperationException("The updated DNS record was not an A record.");
        }

        Require(
            updatedARecord.Data == "192.0.2.2" && updatedARecord.TimeToLiveSeconds == 120,
            "The DNS update did not preserve the expected values.");

        await api.DeleteDnsRecordByIdAsync(domainId, recordId);
        var remaining = await api.ListDnsRecordsAsync(domainId, host: state.DnsHost);
        Require(remaining.Count == 0, "The DNS record was not deleted.");
        WriteLine("DNS CRUD operations passed.");
    }

    private static async Task TestForwardsAsync(
        IDomeneshopEndpoints api,
        int domainId,
        SmokeTestState state)
    {
        var existing = await api.ListForwardsAsync(domainId);
        Require(
            existing.All(forward => !IsHost(forward.Host, state.ForwardHost)),
            $"The test forward host {state.ForwardHost} already exists.");

        // As with DNS, track the host before creation to handle partial failures.
        state.ForwardHostsToCleanup.Add(state.ForwardHost);

        var newForward = new HttpForwardModel
        {
            Host = state.ForwardHost,
            Url = "https://example.com/",
            Frame = false
        };
        await api.AddForwardAsync(domainId, newForward);

        var found = await api.FindForwardByHostAsync(domainId, state.ForwardHost);
        Require(
            IsHost(found.Host, state.ForwardHost) &&
            found.Url == "https://example.com/" &&
            found.Frame == false,
            "The created HTTP forward had unexpected values.");

        await api.UpdateForwardByHostAsync(
            domainId,
            state.ForwardHost,
            found with { Url = "https://example.org/", Frame = true });
        var updated = await api.FindForwardByHostAsync(domainId, state.ForwardHost);
        Require(
            updated.Url == "https://example.org/" && updated.Frame == true,
            "The HTTP forward update returned unexpected values.");

        var listed = await api.ListForwardsAsync(domainId);
        Require(
            listed.Any(forward => IsHost(forward.Host, state.ForwardHost)),
            "The HTTP forward list did not contain the created forward.");

        await api.DeleteForwardByHostAsync(domainId, state.ForwardHost);
        var remaining = await api.ListForwardsAsync(domainId);
        Require(
            remaining.All(forward => !IsHost(forward.Host, state.ForwardHost)),
            "The HTTP forward was not deleted.");
        state.ForwardHostsToCleanup.Remove(state.ForwardHost);
        WriteLine("HTTP forward CRUD operations passed.");
    }

    private static async Task TestDdnsAsync(
        IDomeneshopEndpoints api,
        int domainId,
        SmokeTestState state)
    {
        var existingRecords = await api.ListDnsRecordsAsync(domainId);
        Require(
            !existingRecords.Any(record => IsDdnsRecord(record, state)),
            $"The test Dynamic DNS host {state.DdnsFqdn} already exists.");

        state.DnsHostsToCleanup.Add(state.DdnsHost);
        state.DnsHostsToCleanup.Add(state.DdnsFqdn);

        await api.DdnsUpdateAsync(state.DdnsFqdn, "192.0.2.10");
        var createdRecords = await api.ListDnsRecordsAsync(domainId);
        Require(
            createdRecords.Any(record => IsDdnsRecord(record, state)),
            "Dynamic DNS did not create a test record.");

        await api.DdnsUpdateAsync(state.DdnsFqdn, "192.0.2.11");
        var updatedRecords = await api.ListDnsRecordsAsync(domainId);
        Require(
            updatedRecords.Any(record =>
                IsDdnsRecord(record, state) && record is ADnsRecordModel aRecord && aRecord.Data == "192.0.2.11"),
            "Dynamic DNS did not update the test record.");

        WriteJson((IReadOnlyList<DnsRecordModel>)updatedRecords
            .Where(record => IsDdnsRecord(record, state))
            .ToArray());
        WriteLine("Dynamic DNS create/update operations passed; cleanup will remove the test record.");
    }

    private static async Task CleanupAsync(
        IDomeneshopEndpoints api,
        int domainId,
        SmokeTestState state)
    {
        if (state.ForwardHostsToCleanup.Count > 0)
        {
            var forwards = await api.ListForwardsAsync(domainId);
            foreach (var forward in forwards.Where(forward =>
                IsTrackedHost(forward.Host, state.ForwardHostsToCleanup)))
            {
                await api.DeleteForwardByHostAsync(domainId, forward.Host!);
            }
        }

        if (state.DnsHostsToCleanup.Count > 0)
        {
            var records = await api.ListDnsRecordsAsync(domainId);
            foreach (var record in records.Where(record =>
                IsTrackedHost(record.Host, state.DnsHostsToCleanup)))
            {
                await api.DeleteDnsRecordByIdAsync(domainId, record.Id);
            }
        }

        var remainingForwards = await api.ListForwardsAsync(domainId);
        Require(
            remainingForwards.All(forward =>
                !IsTrackedHost(forward.Host, state.ForwardHostsToCleanup)),
            "Cleanup left an HTTP forward behind.");

        var remainingRecords = await api.ListDnsRecordsAsync(domainId);
        Require(
            remainingRecords.All(record =>
                !IsTrackedHost(record.Host, state.DnsHostsToCleanup)),
            "Cleanup left a DNS record behind.");

        WriteLine("Cleanup complete; no Playground test resources remain.");
    }

    private static bool IsDdnsRecord(DnsRecordModel record, SmokeTestState state) =>
        IsHost(record.Host, state.DdnsHost) || IsHost(record.Host, state.DdnsFqdn);

    private static bool IsTrackedHost(string? actualHost, IEnumerable<string> expectedHosts) =>
        actualHost is not null && expectedHosts.Any(expected => IsHost(actualHost, expected));

    private static bool IsHost(string? actualHost, string expectedHost) =>
        string.Equals(
            actualHost?.TrimEnd('.'),
            expectedHost.TrimEnd('.'),
            StringComparison.OrdinalIgnoreCase);

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void WriteJson<T>(
        T value,
        [CallerArgumentExpression(nameof(value))] string variableName = "")
    {
        var variableNameTrue = new string([.. variableName.TakeWhile(char.IsLetterOrDigit)]);
        var json = JsonSerializer.Serialize(value, typeof(T), _jsonSerializerContext);
        WriteLine($"{variableNameTrue}: {json}");
    }

    private sealed class SmokeTestState
    {
        public SmokeTestState(string domainName)
        {
            var suffix = Guid.NewGuid().ToString("N");
            DnsHost = $"dns-{suffix}";
            // Work around the observed Domeneshop forward-item route issue with hyphenated hosts.
            ForwardHost = $"forward{suffix}";
            DdnsHost = $"ddns-{suffix}";
            DdnsFqdn = $"{DdnsHost}.{domainName}";
        }

        public string DnsHost { get; }

        public string ForwardHost { get; }

        public string DdnsHost { get; }

        public string DdnsFqdn { get; }

        public HashSet<string> DnsHostsToCleanup { get; } = new(StringComparer.OrdinalIgnoreCase);

        public HashSet<string> ForwardHostsToCleanup { get; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
