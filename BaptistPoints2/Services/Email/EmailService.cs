using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BaptistPoints2.Services.Email;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink)
    {
        var host = _config["Email:Host"] ?? throw new InvalidOperationException("Email host is not configured.");
        var port = int.Parse(_config["Email:Port"] ?? "2525"); 
        var username = _config["Email:Username"] ?? throw new InvalidOperationException("Email username is not configured.");
        var password = _config["Email:Password"] ?? throw new InvalidOperationException("Email password is not configured.");
        var from = _config["Email:From"] ?? throw new InvalidOperationException("Email from address is not configured.");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Baptist Points 2.0 - Password Reset Request";

        message.Body = new TextPart("html")
        {
           Text = $"""
                <h2>Password Reset Request</h2>
                <p>A password reset was requested for your Baptist Points 2.0 admin account.</p>
                <p>Click the link below to reset your password. This link expires in <strong>15 minutes</strong>.</p>
                <p><a href="{resetLink}">Reset My Password</a></p>
                <p>If you did not request this, you can safely ignore this email.</p>
                <hr/>
                <small>Baptist Points 2.0 — Do not reply to this email.</small>
            """
        };

        using var client = new SmtpClient();

        // Skip SSL certificate validation in development only.
        // Mailtrap's CRL check fails on some Windows dev machines.
        // Remove this in production — never skip cert validation on a real mail server.
        client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;

        await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(username, password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

}
