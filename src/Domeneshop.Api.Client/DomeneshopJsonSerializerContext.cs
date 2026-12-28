using Chhaugen.Domeneshop.Api.Client.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chhaugen.Domeneshop.Api.Client;

/// <summary>
/// Provides source-generated JSON serialization metadata for Domeneshop API models.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, AllowOutOfOrderMetadataProperties = true)]
[JsonSerializable(typeof(AddDnsRecordResponseModel))]
[JsonSerializable(typeof(DomainModel))]
[JsonSerializable(typeof(IReadOnlyList<DomainModel>))]
[JsonSerializable(typeof(DomainServicesModel))]
[JsonSerializable(typeof(HttpForwardModel))]
[JsonSerializable(typeof(IReadOnlyList<HttpForwardModel>))]
[JsonSerializable(typeof(InvoiceCurrency))]
[JsonSerializable(typeof(InvoiceModel))]
[JsonSerializable(typeof(IReadOnlyList<InvoiceModel>))]
[JsonSerializable(typeof(InvoiceStatus))]
[JsonSerializable(typeof(InvoiceType))]
[JsonSerializable(typeof(DnsRecordModel))]
[JsonSerializable(typeof(ADnsRecordModel))]
[JsonSerializable(typeof(AaaaDnsRecordModel))]
[JsonSerializable(typeof(AnameDnsRecordModel))]
[JsonSerializable(typeof(CaaDnsRecordModel))]
[JsonSerializable(typeof(CnameDnsRecordModel))]
[JsonSerializable(typeof(DsDnsRecordModel))]
[JsonSerializable(typeof(HttpsDnsRecordModel))]
[JsonSerializable(typeof(MxDnsRecordModel))]
[JsonSerializable(typeof(NsDnsRecordModel))]
[JsonSerializable(typeof(SrvDnsRecordModel))]
[JsonSerializable(typeof(SvcbDnsRecordModel))]
[JsonSerializable(typeof(SshfpDnsRecordModel))]
[JsonSerializable(typeof(TlsaDnsRecordModel))]
[JsonSerializable(typeof(TxtDnsRecordModel))]
[JsonSerializable(typeof(IReadOnlyList<DnsRecordModel>))]
[JsonSerializable(typeof(RecordType))]
[JsonSerializable(typeof(Status))]
[JsonSerializable(typeof(Webhotel))]
public partial class DomeneshopJsonSerializerContext : JsonSerializerContext
{ }
