using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Shared.Utilities;
using System.Net.Mime;

namespace VisitorManagement.Core.Services
{
    public class EmailService : IEmailService
    {
        private readonly ISmtpSettingsRepository _smtpSettingsRepo;
        private readonly IEmailTemplateRepository _emailTemplateRepo;

        public EmailService(ISmtpSettingsRepository smtpSettingsRepo,IEmailTemplateRepository emailTemplateRepo)
        {
            _smtpSettingsRepo = smtpSettingsRepo;
            _emailTemplateRepo = emailTemplateRepo;
        }

        public async Task<bool> SendEmailAsync(string to, string subjectFallback, string qrBase64, string qrImagePath, Dictionary<string, string> placeholders = null)
        {

            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("Recipient email cannot be null or empty.", nameof(to));

            if (string.IsNullOrWhiteSpace(qrImagePath))
                throw new ArgumentException("QR image path is required.", nameof(qrImagePath));


            try
            {
                var smtp = await _smtpSettingsRepo.GetSettingsAsync();
                if (smtp == null)
                    throw new InvalidOperationException("SMTP settings not found.");

                var template = await _emailTemplateRepo.GetDefaultTemplateAsync();
                if (template == null)
                    throw new InvalidOperationException("Email template not found.");

                string htmlBody = $"{template.Salutation}<br/>{template.Body}<br/>{template.Footer}";

                if (placeholders != null)
                {
                    foreach (var kvp in placeholders)
                        htmlBody = htmlBody.Replace(kvp.Key, kvp.Value);
                }

                var qrImage = new LinkedResource(qrImagePath, MediaTypeNames.Image.Jpeg)
                {
                    ContentId = "QrImageCID",
                    TransferEncoding = TransferEncoding.Base64
                };

                string htmlBodyWithImage = htmlBody.Replace("#QRCodeImage", "<img src=\"cid:QrImageCID\" alt=\"QR Code\" style=\"width:120px;height:auto;\" />");

                AlternateView htmlView = AlternateView.CreateAlternateViewFromString(htmlBodyWithImage, null, MediaTypeNames.Text.Html);
                htmlView.LinkedResources.Add(qrImage);

                var message = new MailMessage
                {
                    From = new MailAddress(smtp.EmailId),
                    Subject = template.Subject ?? subjectFallback,
                    IsBodyHtml = true
                };
                message.AlternateViews.Add(htmlView);
                message.To.Add(to);
               

                using var smtpClient = new SmtpClient(smtp.Smtp, smtp.Port)
                {
                    Credentials = new NetworkCredential(smtp.EmailId, EncryptionUtility.Decrypt(smtp.Password)),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                //throw new Exception($"Failed to send email to {to}. Error: {ex.Message}", ex);
                throw;
            }
        }

    }
}
