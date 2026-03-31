using emailapi.Models;
using Microsoft.AspNetCore.Http;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace emailapi.Services
{
    public class EmailService : IEmailService
    {
        private readonly IBlobService _blobService;
        private readonly IHistoryService _historyService;
        private readonly string? _apiKey;
        private readonly SendGridClient? _sgClient;

        public EmailService(
            IBlobService blobService,
            IHistoryService historyService,
            IConfiguration configuration)
        {
            _blobService = blobService;
            _historyService = historyService;

            _apiKey = configuration["SENDGRID_API_KEY"];

            if (!string.IsNullOrEmpty(_apiKey))
            {
                _sgClient = new SendGridClient(_apiKey);
            }

        }

        public async Task<EmailSendResult> SendAsync(EmailRequest request, IFormFile? attachment)
        {
            string status = "failed";
            string message = "Email failed";
            string? blobUrl = null;

            var attachmentsMeta = new List<AttachmentMeta>();

            try
            {
                if (attachment != null)
                {
                    var uploadResult = await _blobService.UploadAsync(attachment);
                    blobUrl = uploadResult.BlobUrl;

                    attachmentsMeta.Add(new AttachmentMeta
                    {
                        FileName = attachment.FileName,
                        SizeBytes = attachment.Length,
                        ContentType = attachment.ContentType,
                        BlobUrl = blobUrl 
                    });
                }

                // 📧 2. Send email (if SendGrid available)
                if (_sgClient == null)
                {
                    status = "sent";
                    message = "Email sent successfully (mock mode)";
                }
                else
                {
                    var from = new EmailAddress(request.From);
                    var subject = request.Subject;
                    var toEmails = request.To.Split(',')
                                            .Select(e => new EmailAddress(e.Trim()))
                                            .ToList();
                    var msg = MailHelper.CreateSingleEmailToMultipleRecipients(
                        from,
                        toEmails,
                        subject,
                        request.Body,
                        request.Body
                    );
                    if (attachment != null)
                    {
                        using var ms = new MemoryStream();
                        await attachment.CopyToAsync(ms);
                        var fileBytes = ms.ToArray();

                        msg.AddAttachment(attachment.FileName, Convert.ToBase64String(fileBytes));
                    }
                    var response = await _sgClient.SendEmailAsync(msg);
                    status = response.IsSuccessStatusCode ? "sent" : "failed";
                    message = status == "sent"
                        ? "Email sent successfully"
                        : $"SendGrid failed: {response.StatusCode}";
                }
                var log = new EmailLog
                {
                    To = request.To.Split(',').Select(e => e.Trim()).ToList(),
                    From = request.From,
                    Subject = request.Subject,
                    Status = status,
                    ErrorMessage = status == "failed" ? message : null,
                    SentAt = DateTime.UtcNow,
                    Attachments = attachmentsMeta
                };
                await _historyService.LogAsync(log);
                return new EmailSendResult
                {
                    Status = status,
                    Message = message,
                    LogId = log.Id
                };
            }
            catch (Exception ex)
            {
                var log = new EmailLog
                {
                    To = request.To.Split(',').Select(e => e.Trim()).ToList(),
                    From = request.From,
                    Subject = request.Subject,
                    Status = "failed",
                    ErrorMessage = ex.Message,
                    SentAt = DateTime.UtcNow,
                    Attachments = attachmentsMeta
                };
                Console.WriteLine("About to log email...");
                await _historyService.LogAsync(log);
                Console.WriteLine("Logged email successfully");
                throw;
            }
        }
    }
}