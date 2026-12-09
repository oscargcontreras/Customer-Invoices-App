using System.ComponentModel.DataAnnotations;

namespace CustomerInvoices_Backend.Api.Requests
{
    public sealed class CreateInvoiceRequest
    {
        [Required]
        public Guid CustomerId { get; init; }

        [Range(0, int.MaxValue)]
        public int TotalAmount { get; init; }

        [Required(AllowEmptyStrings = false)]
        public string Status { get; init; } = string.Empty;
    }
}
