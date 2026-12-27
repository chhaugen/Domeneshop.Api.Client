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
[JsonSerializable(typeof(InvoiceCurrencyEnum))]
[JsonSerializable(typeof(InvoiceModel))]
[JsonSerializable(typeof(IReadOnlyList<InvoiceModel>))]
[JsonSerializable(typeof(InvoiceStatusEnum))]
[JsonSerializable(typeof(InvoiceTypeEnum))]
[JsonSerializable(typeof(DnsRecordModel))]
[JsonSerializable(typeof(ARecordModel))]
[JsonSerializable(typeof(AaaaRecordModel))]
[JsonSerializable(typeof(CnameRecordModel))]
[JsonSerializable(typeof(MxRecordModel))]
[JsonSerializable(typeof(SrvRecordModel))]
[JsonSerializable(typeof(TlsaRecordModel))]
[JsonSerializable(typeof(TxtRecordModel))]
[JsonSerializable(typeof(IReadOnlyList<DnsRecordModel>))]
[JsonSerializable(typeof(RecordTypeEnum))]
[JsonSerializable(typeof(StatusEnum))]
[JsonSerializable(typeof(WebhotelEnum))]
public partial class DomeneshopJsonSerializerContext : JsonSerializerContext
{ }
