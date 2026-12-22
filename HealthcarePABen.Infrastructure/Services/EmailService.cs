using MailKit;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using PAHub.Application.Interfaces;
using MailKitSmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace PAHub.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendOtpAsync(string email, string otp)
    {
        var settings = _configuration.GetSection("EmailSettings");

        var smtpServer = settings["Host"]
            ?? throw new InvalidOperationException("SMTP server is missing.");

        var port = int.Parse(settings["Port"] ?? "587");

        var username = settings["Username"]
            ?? throw new InvalidOperationException("SMTP username is missing.");

        var password = settings["Password"]
            ?? throw new InvalidOperationException("SMTP password is missing.");

        var fromEmail = settings["SenderEmail"]
            ?? throw new InvalidOperationException("Sender email is missing.");

        var message = new MimeMessage();

        message.From.Add(new MailboxAddress("PAHub Admin", fromEmail));
        message.To.Add(MailboxAddress.Parse(email));

        message.Subject = "PAHub - Password Reset OTP";

        message.Body = new BodyBuilder
        {
            HtmlBody = $"""
                <h2>PAHub Password Reset</h2>
                <p>Your OTP is:</p>
                <h1>{otp}</h1>
                <p>This OTP expires in 5 minutes.</p>
                <p>Please do not share this OTP with anyone.</p>
                """
        }.ToMessageBody();

        using var client = new MailKitSmtpClient();

        client.Timeout = 15000;

        try
        {
            Console.WriteLine("Connecting to Microsoft SMTP...");

            await client.ConnectAsync(
                smtpServer,
                port,
                SecureSocketOptions.StartTls);

            Console.WriteLine("SMTP connected.");

            await client.AuthenticateAsync(username, password);

            Console.WriteLine("SMTP authentication successful.");

            await client.SendAsync(message);

            Console.WriteLine("OTP email sent successfully.");
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(true);
            }
        }
    }
}
