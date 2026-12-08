namespace CustomerInvoices_Backend.Application.Abstractions.Email
{
    public sealed record EmailMessage(
        IReadOnlyCollection<string> To,
        string Subject,
        string HtmlBody,
        string? TextBody = null);
}
