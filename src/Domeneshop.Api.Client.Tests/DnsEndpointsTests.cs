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
        var aRecord = record as ADnsRecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");
        await Assert.That(aRecord.Host).IsEqualTo(host);

        await _api.UpdateDnsRecordByIdAsync(1, recordId, aRecord with { Data = "192.0.2.2" });

        record = await _api.FindDnsRecordByIdAsync(1, recordId);
        aRecord = record as ADnsRecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");
        await Assert.That(aRecord.Data).IsEqualTo("192.0.2.2");

        var records = await _api.ListDnsRecordsAsync(
            1,
            host: host,
            type: RecordType.A);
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
            DomeneshopJsonSerializerContext.Default) as ADnsRecordModel
            ?? throw new InvalidOperationException("Expected an A DNS record.");

        await Assert.That(record.Data).IsEqualTo("192.0.2.1");
        await Assert.That(record.Type).IsEqualTo(RecordType.A);
    }

    [Test]
    public async Task DnsRecordJsonDeserializesControlPanelTypes()
    {
        const string json = """
            [
              {"flags":"128","data":"test.com","host":"ass","id":9011337,"tag":"1","ttl":3600,"type":"CAA"},
              {"alg":"8","data":"8d61a24555b582725e925161677b74d76a164ee760d507f49308f3187068cb3c","digest":"2","host":"ass","id":9011342,"tag":"9986","ttl":3600,"type":"DS"},
              {"data":". alpn=\"h3,h2\"","host":"test","id":9011348,"ttl":3600,"type":"HTTPS","validated":-395},
              {"data":"ns1.example.com.","host":"ass","id":9011350,"ttl":3600,"type":"NS"},
              {"data":"ass.example.com. alpn=\"h2\"","host":"_ass","id":9011378,"ttl":3600,"type":"SVCB","validated":-395},
              {"data":"srv.example.com.","host":"_minecraft._tcp","id":7525063,"port":"25561","priority":"10","ttl":3600,"type":"SRV","weight":"100"},
              {"data":"alias.example.com.","host":"alias","id":1,"ttl":3600,"type":"ANAME"}
            ]
            """;

        var records = JsonSerializer.Deserialize(
            json,
            typeof(IReadOnlyList<DnsRecordModel>),
            DomeneshopJsonSerializerContext.Default) as IReadOnlyList<DnsRecordModel>
            ?? throw new InvalidOperationException("Expected DNS records.");

        await Assert.That(records.Count).IsEqualTo(7);

        var caa = records[0] as CaaDnsRecordModel
            ?? throw new InvalidOperationException("Expected a CAA DNS record.");
        await Assert.That(caa.Flags.GetValueOrDefault()).IsEqualTo(128);
        await Assert.That(caa.Tag.GetValueOrDefault()).IsEqualTo(1);

        var ds = records[1] as DsDnsRecordModel
            ?? throw new InvalidOperationException("Expected a DS DNS record.");
        await Assert.That(ds.Tag.GetValueOrDefault()).IsEqualTo(9986);
        await Assert.That(ds.Alg.GetValueOrDefault()).IsEqualTo(8);
        await Assert.That(ds.Digest.GetValueOrDefault()).IsEqualTo(2);

        // HTTPS is read-only through the public API; this verifies response deserialization only.
        var https = records[2] as HttpsDnsRecordModel
            ?? throw new InvalidOperationException("Expected an HTTPS DNS record.");
        await Assert.That(https.Validated.GetValueOrDefault()).IsEqualTo(-395);
        await Assert.That(https.Data).IsEqualTo(". alpn=\"h3,h2\"");

        var ns = records[3] as NsDnsRecordModel
            ?? throw new InvalidOperationException("Expected an NS DNS record.");
        await Assert.That(ns.Data).IsEqualTo("ns1.example.com.");

        // SVCB is also read-only; this verifies response deserialization only.
        var svcb = records[4] as SvcbDnsRecordModel
            ?? throw new InvalidOperationException("Expected a SVCB DNS record.");
        await Assert.That(svcb.Validated.GetValueOrDefault()).IsEqualTo(-395);
        await Assert.That(svcb.Data).IsEqualTo("ass.example.com. alpn=\"h2\"");

        var srv = records[5] as SrvDnsRecordModel
            ?? throw new InvalidOperationException("Expected a SRV DNS record.");
        await Assert.That((int)srv.Priority.GetValueOrDefault()).IsEqualTo(10);
        await Assert.That((int)srv.Weight.GetValueOrDefault()).IsEqualTo(100);
        await Assert.That((int)srv.Port.GetValueOrDefault()).IsEqualTo(25561);

        var aname = records[6] as AnameDnsRecordModel
            ?? throw new InvalidOperationException("Expected an ANAME DNS record.");
        await Assert.That(aname.Data).IsEqualTo("alias.example.com.");
    }

    [Test]
    public async Task SshfpRecordJsonDeserializesUndocumentedType()
    {
        const string json = """{"algorithm":"1","data":"7ff8b87b","hash_type":"2","host":"ssh","id":42,"ttl":3600,"type":"SSHFP"}""";

        var record = JsonSerializer.Deserialize(
            json,
            typeof(DnsRecordModel),
            DomeneshopJsonSerializerContext.Default) as SshfpDnsRecordModel
            ?? throw new InvalidOperationException("Expected an SSHFP DNS record.");

        await Assert.That(record.Algorithm).IsEqualTo(1);
        await Assert.That(record.HashType).IsEqualTo(2);
        await Assert.That(record.Data).IsEqualTo("7ff8b87b");
        await Assert.That(record.Type).IsEqualTo(RecordType.SSHFP);
    }

    [Test]
    public async Task CaaRecordJsonUsesApiStringValues()
    {
        var record = new CaaDnsRecordModel
        {
            Host = "caa",
            Flags = 128,
            Tag = 1,
            Data = "letsencrypt.org"
        };

        var json = JsonSerializer.Serialize(
            record,
            typeof(DnsRecordModel),
            DomeneshopJsonSerializerContext.Default);

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        await Assert.That(root.GetProperty("flags").GetString()).IsEqualTo("128");
        await Assert.That(root.GetProperty("tag").GetString()).IsEqualTo("1");
    }

    [Test]
    public async Task NumericRecordFieldsJsonUseApiStringValues()
    {
        (DnsRecordModel Record, string[] Properties)[] records =
        [
            (new MxDnsRecordModel { Priority = 10 }, ["priority"]),
            (new SrvDnsRecordModel { Priority = 10, Weight = 20, Port = 443 }, ["priority", "weight", "port"]),
            (new TlsaDnsRecordModel { Usage = 3, Selector = 1, Dtype = 1 }, ["usage", "selector", "dtype"]),
            (new DsDnsRecordModel { Tag = 9986, Alg = 8, Digest = 2 }, ["tag", "alg", "digest"]),
            (new HttpsDnsRecordModel { Priority = 1 }, ["priority"]),
            (new SvcbDnsRecordModel { Priority = 1 }, ["priority"]),
            (new SshfpDnsRecordModel { Algorithm = 1, HashType = 2 }, ["algorithm", "hash_type"])
        ];

        foreach (var (record, properties) in records)
        {
            var json = JsonSerializer.Serialize(
                record,
                typeof(DnsRecordModel),
                DomeneshopJsonSerializerContext.Default);

            using var document = JsonDocument.Parse(json);
            foreach (var property in properties)
            {
                await Assert.That(document.RootElement.GetProperty(property).ValueKind)
                    .IsEqualTo(JsonValueKind.String);
            }
        }
    }

    [Test]
    public async Task WritableDnsRecordHierarchyRoundTrips()
    {
        DnsRecordModel[] records =
        [
            new ADnsRecordModel { Host = "hierarchy-a", Data = "192.0.2.1" },
            new AaaaDnsRecordModel { Host = "hierarchy-aaaa", Data = "2001:db8::1" },
            new AnameDnsRecordModel { Host = "hierarchy-aname", Data = "target.example.com" },
            new CaaDnsRecordModel
            {
                Host = "hierarchy-caa",
                Flags = 128,
                Tag = 1,
                Data = "letsencrypt.org"
            },
            new CnameDnsRecordModel { Host = "hierarchy-cname", Data = "target.example.com" },
            new DsDnsRecordModel
            {
                Host = "hierarchy-ds",
                Tag = 9986,
                Alg = 8,
                Digest = 2,
                Data = "8d61a24555b582725e925161677b74d76a164ee760d507f49308f3187068cb3c"
            },
            new MxDnsRecordModel { Host = "hierarchy-mx", Data = "mx.example.com", Priority = 10 },
            new NsDnsRecordModel { Host = "hierarchy-ns", Data = "ns1.example.com" },
            new SrvDnsRecordModel
            {
                Host = "hierarchy-srv",
                Data = "srv.example.com",
                Priority = 20,
                Weight = 30,
                Port = 443
            },
            new SshfpDnsRecordModel
            {
                Host = "hierarchy-sshfp",
                Algorithm = 1,
                HashType = 2,
                Data = "7FF8B87B"
            },
            new TlsaDnsRecordModel
            {
                Host = "hierarchy-tlsa",
                Data = "7FF8B87B",
                Usage = 3,
                Selector = 1,
                Dtype = 1
            },
            new TxtDnsRecordModel { Host = "hierarchy-txt", Data = "v=spf1 -all" }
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

    private static ADnsRecordModel NewRecord(string host) => new()
    {
        Host = host,
        TimeToLiveSeconds = 60,
        Data = "192.0.2.1"
    };

    public void Dispose() => _httpClient.Dispose();
}