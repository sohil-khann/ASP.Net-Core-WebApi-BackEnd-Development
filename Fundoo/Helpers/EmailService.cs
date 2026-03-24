namespace Fundoo.Helpers;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string toEmail, string subject, string body)
    {
        _logger.LogInformation("Fake email sent to {Email}. Subject: {Subject}. Body: {Body}", toEmail, subject, body);
        return Task.CompletedTask;
    }
}
