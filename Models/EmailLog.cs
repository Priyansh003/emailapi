using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace emailapi.Models
{
    public class EmailLog
    {
        [BsonId, BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }
        public List<string> To { get; set; }
        public string From { get; set; }
        public string Subject { get; set; }
        public string Status { get; set; }
        public string? ErrorMessage { get; set; }
        public List<AttachmentMeta> Attachments { get; set; }
        public DateTime SentAt { get; set; }
    }
    public class AttachmentMeta
    {
        public string FileName { get; set; }
        public long SizeBytes { get; set; }
        public string ContentType { get; set; }
        public string BlobUrl { get; set; }
    }
}
