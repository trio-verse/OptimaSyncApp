using System.Net;
using System.Net.Mail;

namespace OptimaSyncApp.Services
{
    public class SmtpEmailService(IConfiguration config) : IEmailService
    {
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var host = config["SmtpSettings:Server"]!;
            var port = int.Parse(config["SmtpSettings:Port"] ?? "587");
            var username = config["SmtpSettings:Username"]!;
            var password = config["SmtpSettings:Password"]!;
            var from = config["SmtpSettings:SenderEmail"]!;

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage(from, toEmail, subject, body)
            {
                IsBodyHtml = true
            };

            await client.SendMailAsync(mailMessage);
        }
    }
}
