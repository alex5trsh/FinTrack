using Microsoft.Extensions.Options;
using MimeKit;
using ServerFinTrack.Models;

namespace ServerFinTrack.Services.Confirmation
{
    public class EmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendAsync(string toEmail, string subject, string body)
        {
            const int maxRetries = 3;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var email = new MimeMessage();

                    email.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
                    email.To.Add(MailboxAddress.Parse(toEmail));
                    email.Subject = subject;

                    email.Body = new TextPart("plain")
                    {
                        Text = body
                    };

                    using var smtp = new MailKit.Net.Smtp.SmtpClient();

                    await smtp.ConnectAsync(_settings.SmtpServer, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                    await smtp.AuthenticateAsync(_settings.Username, _settings.Password);

                    await smtp.SendAsync(email);
                    await smtp.DisconnectAsync(true);
                    return;
                }
                catch (Exception ex)
                {
                    if (attempt == maxRetries)
                        throw; 

                    await Task.Delay(1000 * attempt);
                }
            }
        }
    }
}
