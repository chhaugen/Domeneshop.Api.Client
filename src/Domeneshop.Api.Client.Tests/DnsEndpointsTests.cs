using Chhaugen.Domeneshop.Api.Client.Models;
using Chhaugen.Domeneshop.Api.Client.Tests.Fakes;
using Refit;
using System.Text.Json;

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
            DomeneshopJsonSerializerContext.Default);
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
        var aRecord = record as ARecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");
        await Assert.That(aRecord.Host).IsEqualTo(host);

        await _api.UpdateDnsRecordByIdAsync(1, recordId, aRecord with { Data = "192.0.2.2" });

        record = await _api.FindDnsRecordByIdAsync(1, recordId);
        aRecord = record as ARecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");
        await Assert.That(aRecord.Data).IsEqualTo("192.0.2.2");

        var records = await _api.ListDnsRecordsAsync(
            1,
            host: host,
            type: RecordTypeEnum.A);
        await Assert.That(records.Count).IsEqualTo(1);

        await _api.DeleteDnsRecordByIdAsync(1, recordId);

        var remaining = await _api.ListDnsRecordsAsync(1, host: host);
        await Assert.That(remaining.Count).IsEqualTo(0);
    }

    [Test]
    public async Task DnsRecordJsonAllowsTypeAfterOtherProperties()
    {
        const string json = """{"id":1,"host":"www","ttl":3600,"data":"192.0.2.1","type":"A"}""";

        var record = JsonSerializer.Deserialize(
            json,
            typeof(DnsRecordModel),
            DomeneshopJsonSerializerContext.Default) as ARecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");

        await Assert.That(record.Data).IsEqualTo("192.0.2.1");
        await Assert.That(record.Type).IsEqualTo(RecordTypeEnum.A);
    }

    [Test]
    public async Task DnsRecordHierarchyRoundTripsAllTypes()
    {
        DnsRecordModel[] records =
        [
            new ARecordModel { Host = "hierarchy-a", Data = "192.0.2.1" },
            new AaaaRecordModel { Host = "hierarchy-aaaa", Data = "2001:db8::1" },
            new CnameRecordModel { Host = "hierarchy-cname", Data = "target.example.com" },
            new MxRecordModel { Host = "hierarchy-mx", Data = "mx.example.com", Priority = 10 },
            new SrvRecordModel
            {
                Host = "hierarchy-srv",
                Data = "srv.example.com",
                Priority = 20,
                Weight = 30,
                Port = 443
            },
            new TlsaRecordModel
            {
                Host = "hierarchy-tlsa",
                Data = "7FF8B87B",
                Usage = 3,
                Selector = 1,
                Dtype = 1
            },
            new TxtRecordModel { Host = "hierarchy-txt", Data = "v=spf1 -all" }
        ];

        foreach (var record in records)
        {
            int recordId;
            using (var response = await _api.AddDnsRecordAsync(1, record))
            {
                await response.EnsureSuccessStatusCodeAsync();
                recordId = response.Content?.Id
                    ?? throw new InvalidOperationException("The response did not contain a body.");
            }

            var found = await _api.FindDnsRecordByIdAsync(1, recordId);
            var expected = record with { Id = recordId };
            await Assert.That(found).IsEqualTo(expected);
        }
    }

    private static ARecordModel NewRecord(string host) => new()
    {
        Host = host,
        TimeToLiveSeconds = 60,
        Data = "192.0.2.1"
    };

    public void Dispose() => _httpClient.Dispose();
}