using emailapi.Models;
using emailapi.Repositories;

namespace emailapi.Services
{
    public class HistoryService : IHistoryService
    {
        private readonly EmailRepository _repository;

        public HistoryService(EmailRepository repository)
        {
            _repository = repository;
        }

        public async Task LogAsync(EmailLog log)
        {
            Console.WriteLine("Mongo: inserting log...");

            log.SentAt = DateTime.UtcNow;

            await _repository.SaveAsync(log);

            Console.WriteLine("Mongo: insert complete");
        }

        public async Task<List<EmailLog>> GetHistoryAsync(EmailHistoryFilter filter)
        {
            return await _repository.GetAsync(filter);
        }
    }
}