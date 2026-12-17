namespace CustomerInvoices_Backend.Application.Invoices.Exceptions
{
    public class InvoiceProcessingInProgressException(string message) : Exception(message);
}
