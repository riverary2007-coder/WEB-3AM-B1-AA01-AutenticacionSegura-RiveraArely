using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity.UI.Services;
using MimeKit;

namespace CordilleraAutomotriz.Services;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _config;

    public EmailSender(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(
        string email, string subject, string htmlMessage)
    {
        var from = _config["EmailSettings:From"]
            ?? throw new InvalidOperationException("Falta configurar EmailSettings:From.");

        var password = _config["EmailSettings:AppPassword"]
            ?? throw new InvalidOperationException("Falta configurar EmailSettings:AppPassword.");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(from));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlMessage }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(from, password);
        var respuesta = await client.SendAsync(message);
        Console.WriteLine($"Respuesta de Gmail: {respuesta}");
        await client.DisconnectAsync(true);
    }
}