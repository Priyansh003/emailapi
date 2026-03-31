using emailapi.Models;

namespace emailapi.Services
{
    public interface IHistoryService
    {
        Task LogAsync(EmailLog log);
        Task<List<EmailLog>> GetHistoryAsync(EmailHistoryFilter filter);
    }
}
