namespace CustomerInvoices_Backend.Infrastructure.Email
{
    public sealed class EmailSettings
    {
        public const string SectionName = "EmailSettings";

        public string SmtpHost { get; init; } = string.Empty;
        public int SmtpPort { get; init; } = 25;
        public bool EnableSsl { get; init; }
        public string? Username { get; init; }
        public string? Password { get; init; }
        public string FromAddress { get; init; } = string.Empty;
        public string FromName { get; init; } = string.Empty;
    }
}
