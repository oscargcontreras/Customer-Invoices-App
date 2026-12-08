namespace CustomerInvoices_Backend.Domain.Entities
{
    public class Customer
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Customer() { }

        public static Customer Crear(string name)
        {
            DateTime createdAt = DateTime.Now;

            // (string.IsNullOrWhiteSpace(name))
            //throw new DomainException("El nombre es obligatorio.");

            return new Customer { Id = Guid.NewGuid(), Name = name, CreatedAt = createdAt, UpdatedAt = createdAt };
        }
    }
}
