namespace CustomerInvoices_Backend.Application.Invoices.Exceptions
{
    public class CustomerWithoutEmailException(string message) : Exception(message);
}
