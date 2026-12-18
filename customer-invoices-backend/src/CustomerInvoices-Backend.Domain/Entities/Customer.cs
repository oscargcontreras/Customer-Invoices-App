namespace CustomerInvoices_Backend.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Customer() { }

        public static Customer Crear(string name, string email)
        {
            DateTime createdAt = DateTime.UtcNow;

            return new Customer { Id = Guid.NewGuid(), Name = name, Email = email, CreatedAt = createdAt, UpdatedAt = createdAt };
        }

        public void Update(string name, string email)
        {
            Name = name;
            Email = email;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
