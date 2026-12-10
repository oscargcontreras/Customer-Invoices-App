using System.ComponentModel.DataAnnotations;

namespace CustomerInvoices_Backend.Api.Requests
{
    public record CreateCustomerRequest
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(200)]
        public string Name { get; init; } = string.Empty;

        [Required(AllowEmptyStrings = false)]
        [EmailAddress]
        [StringLength(254)]
        public string Email { get; init; } = string.Empty;
    }
}
