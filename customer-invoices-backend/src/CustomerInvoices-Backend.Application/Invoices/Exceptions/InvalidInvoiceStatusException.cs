namespace CustomerInvoices_Backend.Application.Invoices.Exceptions
{
    public class InvalidInvoiceStatusException(string message) : Exception(message);
}
