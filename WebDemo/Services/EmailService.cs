using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using WebDemo.Settings;

namespace WebDemo.Services
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IOptions<EmailSettings> emailOptions, ILogger<EmailService> logger)
        {
            _emailSettings = emailOptions.Value;
            _logger = logger;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                using MailMessage mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(_emailSettings.FromEmail);
                mailMessage.To.Add(toEmail);
                mailMessage.Subject = subject;
                mailMessage.Body = body;

                using SmtpClient smtpClient = new SmtpClient(_emailSettings.Host, _emailSettings.Port);
                smtpClient.Credentials = new NetworkCredential(_emailSettings.FromEmail, _emailSettings.FromPassword);
                smtpClient.EnableSsl = _emailSettings.EnableSsl;

                await smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent to {Email}", toEmail);

                return true;
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Email could not be sent to {Email}. Configure SMTP before using real emails.", toEmail);
                return false;
            }
        }
    }
}
