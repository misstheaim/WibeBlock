using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Identity.Email;

internal sealed class SmtpMailer(IOptions<EmailOptions> options)
{
    public async Task SendAsync(MimeMessage message, CancellationToken cancellationToken)
    {
        message.From.Add(new MailboxAddress(options.Value.FromName, options.Value.FromAddress));
        using var client = new SmtpClient();
        await client.ConnectAsync(options.Value.SmtpHost, options.Value.SmtpPort, SecureSocketOptions.None, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }

    public Task SendTextAsync(string email, string subject, string text)
    {
        var message = new MimeMessage();
        message.To.Add(new MailboxAddress("", email));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = text };
        return SendAsync(message, CancellationToken.None);
    }
}
