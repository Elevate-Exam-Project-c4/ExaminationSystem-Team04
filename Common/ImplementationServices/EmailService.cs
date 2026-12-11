using exam_system.Common.Exceptions;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace exam_system.Common.ImplementsHelperMethods
{
    public class EmailService : IEmailService
    {
        private readonly EmailSetting _settings;

        public EmailService(IOptions<EmailSetting> settings)
        {
            _settings = settings.Value;
        }
        public async Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));

            email.To.Add(MailboxAddress.Parse(to));

            email.Subject = subject;

            email.Body = new TextPart("plain")
            {
                Text = body
            };

            try
            {
                using var smtp = new SmtpClient();

                // Connect To Gmail SMTP
               await smtp.ConnectAsync
                (
                           _settings.SmtpServer,
                           _settings.Port,
                           SecureSocketOptions.StartTls,
                           cancellationToken
                );

                // Authenticate using Gmail credentials
                await smtp.AuthenticateAsync
                    (
                        _settings.UserName,
                        _settings.AppPassword,
                        cancellationToken
                    );
                // Send Email
                await smtp.SendAsync
                    (
                        email,
                        cancellationToken
                    );

                // Disconnect
                await smtp.DisconnectAsync(true, cancellationToken);
            }
            catch(OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new EmailSendingException(
                    "Failed to send email.",
                    ex);
            }
        }
    }
}
