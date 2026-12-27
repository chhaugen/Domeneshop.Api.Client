using Chhaugen.Domeneshop.Api.Client.Models;
using System.Text.Json;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class InvoicesEndpointsTests : FakeApiTestBase
{
    [Test]
    public async Task InvoicesCanBeListedAndFound()
    {
        var invoices = await Api.ListInvoicesAsync();
        await Assert.That(invoices.Count).IsEqualTo(2);

        var paid = await Api.ListInvoicesAsync(InvoiceStatus.Paid);
        await Assert.That(paid.Count).IsEqualTo(0);

        var unpaid = await Api.ListInvoicesAsync(InvoiceStatus.Unpaid);
        await Assert.That(unpaid.Count).IsEqualTo(1);

        var invoice = await Api.FindInvoiceByInvoiceNumberAsync(1001);
        await Assert.That(invoice.Id).IsEqualTo(1001);
        await Assert.That(invoice.Currency == InvoiceCurrency.NOK).IsTrue();
    }

    [Test]
    public async Task InvoiceStatusFilterUsesApiValue()
    {
        foreach (var (status, expectedValue) in new[]
                 {
                     (InvoiceStatus.Paid, "paid"),
                     (InvoiceStatus.Unpaid, "unpaid"),
                     (InvoiceStatus.Settled, "settled")
                 })
        {
            await Api.ListInvoicesAsync(status);
            await Assert.That(Handler.LastRequestUri?.Query).IsEqualTo($"?status={expectedValue}");
        }
    }

    [Test]
    public async Task InvoiceJsonDeserializesCreditNote()
    {
        const string json = """
            [{"amount":-780,"currency":"NOK","id":4695055,"issued_date":"2024-07-01","status":"settled","type":"credit_note","url":"https://domene.shop/invoice?nr=4695055&code=10512734"}]
            """;

        var invoices = JsonSerializer.Deserialize(
            json,
            typeof(IReadOnlyList<InvoiceModel>),
            DomeneshopJsonSerializerContext.Default) as IReadOnlyList<InvoiceModel>
            ?? throw new InvalidOperationException("Expected invoices.");

        await Assert.That(invoices.Count).IsEqualTo(1);
        await Assert.That(invoices[0].Type == InvoiceType.CreditNode).IsTrue();
        await Assert.That(invoices[0].Id).IsEqualTo(4695055);
    }
}
