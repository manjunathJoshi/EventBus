namespace EventBus.Interface
{
    public interface IMessageBus
    {
        Task PublishAsync(string topic, object data);
        void Subscribe(string topic, Func<object, Task> handler);
    }
}
