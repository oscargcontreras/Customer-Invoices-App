using CustomerInvoices_Backend.Application.Abstractions.Email;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CustomerInvoices_Backend.Infrastructure.Email
{
    internal sealed class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(message);

            if (message.To.Count == 0)
            {
                throw new ArgumentException("El correo debe tener al menos un destinatario.", nameof(message));
            }

            var mime = new MimeMessage();
            mime.From.Add(new MailboxAddress(_settings.FromName, _settings.FromAddress));
            mime.To.AddRange(message.To.Select(MailboxAddress.Parse));
            mime.Subject = message.Subject;
            mime.Body = new BodyBuilder
            {
                HtmlBody = message.HtmlBody,
                TextBody = message.TextBody
            }.ToMessageBody();

            using var client = new SmtpClient();

            var socketOptions = _settings.EnableSsl
                ? SecureSocketOptions.Auto
                : SecureSocketOptions.None;

            await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, socketOptions, cancellationToken);

            if (!string.IsNullOrWhiteSpace(_settings.Username))
            {
                await client.AuthenticateAsync(_settings.Username, _settings.Password ?? string.Empty, cancellationToken);
            }

            await client.SendAsync(new SendRequest(mime), cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
    }
}
