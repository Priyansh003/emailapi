using emailapi.Models;

public interface IEmailService
{
    Task<EmailSendResult> SendAsync(
        EmailRequest request,
        IFormFile? attachment);
}