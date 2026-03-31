namespace emailapi.Models
{
    public class EmailHistoryFilter
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? ReceiverEmail { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }
}
