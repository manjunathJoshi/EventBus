namespace EventBus.Models
{
    public class DynamicSubscription
    {
        public int Id { get; set; }

        public string Topic { get; set; } = string.Empty;

        public string CodeString { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}


