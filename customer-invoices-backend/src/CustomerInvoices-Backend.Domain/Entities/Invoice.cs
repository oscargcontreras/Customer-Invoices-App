namespace CustomerInvoices_Backend.Domain.Entities
{
    public class Invoice
    {
        public Guid Id { get; private set; }
        public string Status { get; private set; } = string.Empty;
        public int TotalAmount { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Invoice() { }

        public static Invoice Create(string status, int totalAmount, Guid customerId)
        {
            DateTime createdAt = DateTime.UtcNow;

            return new Invoice { Id = Guid.NewGuid(), Status = status, TotalAmount = totalAmount, CustomerId = customerId, CreatedAt = createdAt, UpdatedAt = createdAt };
        }

        public void Update(string status, int totalAmount, Guid customerId)
        {
            Status = status;
            TotalAmount = totalAmount;
            CustomerId = customerId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateStatus(string status)
        {
            Status = status;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
