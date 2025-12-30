namespace EventBus.Models
{
    public class DynamicSubscriptionRequest
    {
        public string Topic { get; set; }

        // This contains the actual C# code string
        public string CodeString { get; set; }
    }

    public class PublishRequest
    {
        public string Topic { get; set; }
        public object Payload { get; set; }
    }
}
