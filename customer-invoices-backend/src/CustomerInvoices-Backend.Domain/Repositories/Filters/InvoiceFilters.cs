namespace CustomerInvoices_Backend.Domain.Repositories.Filters
{
    public class InvoiceFilters
    {
        public Guid? CustomerId { get; init; }
        public string? Status { get; init; }
    }
}
