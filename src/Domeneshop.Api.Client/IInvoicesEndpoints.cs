using Chhaugen.Domeneshop.Api.Client.Models;
using Refit;

namespace Chhaugen.Domeneshop.Api.Client;

/// <summary>
/// List invoices for your account. Only invoices from the past 3 years are returned.
/// </summary>
public interface IInvoicesEndpoints
{

    /// <summary>
    /// Lists invoices for the account.
    /// </summary>
    /// <param name="status">Optional invoice status filter.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Get("/invoices")]
    Task<IReadOnlyList<InvoiceModel>> ListInvoicesAsync(InvoiceStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds an invoice by its invoice number.
    /// </summary>
    /// <param name="invoiceId">The invoice number.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    [Get($"/invoices/{{{nameof(invoiceId)}}}")]
    Task<InvoiceModel> FindInvoiceByInvoiceNumberAsync(int invoiceId, CancellationToken cancellationToken = default);
}
