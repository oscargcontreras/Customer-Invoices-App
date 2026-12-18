namespace CustomerInvoices_Backend.Application.Customers.Exceptions
{
    public class CustomerEmailAlreadyExistsException(string message) : Exception(message);
}
