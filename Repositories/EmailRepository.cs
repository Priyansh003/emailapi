using MongoDB.Driver;
using emailapi.Models;

namespace emailapi.Repositories
{
    public class EmailRepository
    {
        private readonly IMongoCollection<EmailLog> _collection;

        public EmailRepository(IConfiguration config)
        {
            var settings = config.GetSection("MongoSettings").Get<MongoSettings>();

            Console.WriteLine("MongoDB initialized");

            var client = new MongoClient(settings.ConnectionString);
            var database = client.GetDatabase(settings.DatabaseName);

            _collection = database.GetCollection<EmailLog>(settings.CollectionName);
        }

        public async Task SaveAsync(EmailLog log)
        {
            await _collection.InsertOneAsync(log);
        }

        public async Task<List<EmailLog>> GetAsync(EmailHistoryFilter filter)
        {
            var builder = Builders<EmailLog>.Filter;
            var filters = new List<FilterDefinition<EmailLog>>();

            if (filter.From.HasValue)
                filters.Add(builder.Gte(x => x.SentAt, filter.From.Value));

            if (filter.To.HasValue)
                filters.Add(builder.Lte(x => x.SentAt, filter.To.Value));

            if (!string.IsNullOrEmpty(filter.ReceiverEmail))
                filters.Add(builder.AnyEq(x => x.To, filter.ReceiverEmail));

            var finalFilter = filters.Any()
                ? builder.And(filters)
                : builder.Empty;
            return await _collection
                .Find(finalFilter)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Limit(filter.PageSize)
                .ToListAsync();
        }
    }
}