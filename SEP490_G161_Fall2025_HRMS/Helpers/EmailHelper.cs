using Microsoft.Extensions.Options;
using SEP490_G161_Fall2025_HRMS.Services.AI;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace SEP490_G161_Fall2025_HRMS.Helpers
{
    public class EmailHelper
    {
        private readonly EmailSettings _settings;

        public EmailHelper(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var smtp = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(_settings.Email, _settings.AppPassword),
                EnableSsl = true,
            };

            var message = new MailMessage(_settings.Email, to, subject, body);
            await smtp.SendMailAsync(message);
        }
    }

}
