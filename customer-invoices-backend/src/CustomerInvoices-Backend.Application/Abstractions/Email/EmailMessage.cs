namespace CustomerInvoices_Backend.Application.Abstractions.Email
{
    public sealed record EmailMessage(
        List<string> To,
        string Subject,
        string HtmlBody,
        string? TextBody = null);
}
