using System.Net;
using System.Net.Mail;
using Library.Services.Interfaces.Services;

namespace Library.Services;

public class EmailService : IEmailService
{
    private readonly string _smtpServer;
    private readonly int _smtpPort;
    private readonly string _smtpUsername;
    private readonly string _smtpPassword;
    private readonly string _fromAddress;
    private readonly bool _useSsl;

    public EmailService(
        string smtpServer,
        int smtpPort, 
        string smtpUsername,
        string smtpPassword, 
        string fromAddress, 
        bool useSsl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpServer));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpUsername));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(smtpPassword));
        ArgumentException.ThrowIfNullOrWhiteSpace(nameof(fromAddress));

        _smtpServer = smtpServer;
        _smtpPort = smtpPort;
        _smtpUsername = smtpUsername;
        _smtpPassword = smtpPassword;
        _fromAddress = fromAddress;
        _useSsl = useSsl;
    }

    //Todo: Implement async version.
    //Todo: Add validation and error handling.
    //Todo: Add cc, bcc, attachments support.
    public void SendEmail(string[] toAddress, string subject, string body, bool isHtml = false)
    {
        using var message = new MailMessage();
        message.From = new MailAddress(_fromAddress);
        
        foreach (var address in toAddress)
        {
            message.To.Add(address);
        }

        message.Subject = subject;
        message.Body = body;
        message.IsBodyHtml = isHtml;

        using SmtpClient client = new(_smtpServer, _smtpPort)
        {
            Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
            EnableSsl = _useSsl
        };
        client.Send(message);
    }
}