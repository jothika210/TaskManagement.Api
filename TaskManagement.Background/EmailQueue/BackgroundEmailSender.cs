using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;

namespace TaskManagement.Background.EmailQueue
{
    public class BackgroundEmailSender : BackgroundService
    {
        private readonly IBackgroundEmailQueue _queue;
        private readonly ILogger<BackgroundEmailSender> _logger;
        private readonly string _sendGridApiKey;
        private readonly string _fromEmail;

        public BackgroundEmailSender(IBackgroundEmailQueue queue, ILogger<BackgroundEmailSender> logger, IConfiguration config)
        {
            _queue = queue;
            _logger = logger;
            _sendGridApiKey = config["SendGrid:ApiKey"] ?? throw new ArgumentNullException("SendGrid:ApiKey");
            _fromEmail = config["SendGrid:FromEmail"] ?? "no-reply@example.com";
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var client = new SendGridClient(_sendGridApiKey);

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var email) && email is not null)
                {
                    try
                    {
                        var msg = new SendGridMessage()
                        {
                            From = new EmailAddress(_fromEmail),
                            Subject = email.Subject,
                            PlainTextContent = email.Body,
                            HtmlContent = $"<p>{email.Body}</p>"
                        };
                        msg.AddTo(new EmailAddress(email.To));
                        var response = await client.SendEmailAsync(msg, stoppingToken);
                        _logger.LogInformation("SendGrid response: {Status}", response.StatusCode);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to send email to {To}", email.To);
                       
                    }
                }
                else
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
    }
}
