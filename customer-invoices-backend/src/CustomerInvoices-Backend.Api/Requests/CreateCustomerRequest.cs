using System.ComponentModel.DataAnnotations;

namespace CustomerInvoices_Backend.Api.Requests
{
    public sealed class CreateCustomerRequest
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(200)]
        public string Name { get; init; } = string.Empty;
    }
}
