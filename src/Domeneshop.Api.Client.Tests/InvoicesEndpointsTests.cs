using Chhaugen.Domeneshop.Api.Client.Models;

namespace Chhaugen.Domeneshop.Api.Client.Tests;

public sealed class InvoicesEndpointsTests : FakeApiTestBase
{
    [Test]
    public async Task InvoicesCanBeListedAndFound()
    {
        var invoices = await Api.ListInvoices();
        await Assert.That(invoices.Count).IsEqualTo(2);

        var paid = await Api.ListInvoices(InvoiceStatus.Paid);
        await Assert.That(paid.Count).IsEqualTo(0);

        var unpaid = await Api.ListInvoices(InvoiceStatus.Unpaid);
        await Assert.That(unpaid.Count).IsEqualTo(1);

        var invoice = await Api.FindInvoiceByInvoiceNumberAsync(1001);
        await Assert.That(invoice.Id).IsEqualTo(1001);
        await Assert.That(invoice.Currency == InvoiceCurrency.NOK).IsTrue();
    }
}