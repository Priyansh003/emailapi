namespace emailapi.Models
{
    public class EmailSendResult
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public string? LogId { get; set; }
    }
}
