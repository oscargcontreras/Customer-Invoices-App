namespace CustomerInvoices_Backend.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get; private set; }
        public string Status { get; private set; }
        public int TotalAmount { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Invoice() { }

        public static Invoice Crear(string status, int totalAmount, Guid customerId)
        {
            DateTime createdAt = DateTime.Now;

            // (string.IsNullOrWhiteSpace(name))
            //throw new DomainException("El nombre es obligatorio.");

            return new Invoice { Id = Guid.NewGuid(), Status = status, TotalAmount = totalAmount, CreatedAt = createdAt, UpdatedAt = createdAt };
        }
    }
}
