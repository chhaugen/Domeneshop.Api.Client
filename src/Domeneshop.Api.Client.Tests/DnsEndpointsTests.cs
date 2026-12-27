using Chhaugen.Domeneshop.Api.Client.Models;
using Chhaugen.Domeneshop.Api.Client.Tests.Fakes;
using Refit;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class DnsEndpointsTests : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly IDomeneshopEndpoints _api;

    public DnsEndpointsTests()
    {
        _httpClient = new HttpClient(new FakeDnsHttpMessageHandler())
        {
            BaseAddress = new Uri("https://api.domeneshop.no/v0/")
        };

        _api = RestService.ForGenerated<IDomeneshopEndpoints>(
            _httpClient,
            DomeneshopRefitSettings.Default);
    }

    [Test]
    public async Task AddDnsRecordReturnsIdAndLocation()
    {
        using var response = await _api.AddDnsRecordAsync(1, NewRecord("simulated-add"));
        await response.EnsureSuccessStatusCodeAsync();

        var content = response.Content
            ?? throw new InvalidOperationException("The response did not contain a body.");

        await Assert.That(content.Id > 0).IsTrue();
        await Assert.That(response.Headers?.Location?.ToString())
            .IsEqualTo($"https://api.domeneshop.no/v0/domains/1/dns/{content.Id}");
    }

    [Test]
    public async Task DnsRecordCrudRoundTrip()
    {
        const string host = "simulated-crud";
        int recordId;

        using (var response = await _api.AddDnsRecordAsync(1, NewRecord(host)))
        {
            await response.EnsureSuccessStatusCodeAsync();
            recordId = response.Content?.Id
                ?? throw new InvalidOperationException("The response did not contain a body.");
        }

        var record = await _api.FindDnsRecordByIdAsync(1, recordId);
        await Assert.That(record.Host).IsEqualTo(host);

        await _api.UpdateDnsRecordByIdAsync(1, recordId, record with { Data = "192.0.2.2" });

        record = await _api.FindDnsRecordByIdAsync(1, recordId);
        await Assert.That(record.Data).IsEqualTo("192.0.2.2");

        var records = await _api.ListDnsRecordsAsync(
            1,
            host: host,
            type: RecordTypeEnum.A);
        await Assert.That(records.Count).IsEqualTo(1);

        await _api.DeleteDnsRecordByIdAsync(1, recordId);

        var remaining = await _api.ListDnsRecordsAsync(1, host: host);
        await Assert.That(remaining.Count).IsEqualTo(0);
    }

    private static RecordModel NewRecord(string host) => new()
    {
        Host = host,
        TimeToLiveSeconds = 60,
        Type = RecordTypeEnum.A,
        Data = "192.0.2.1"
    };

    public void Dispose() => _httpClient.Dispose();
}