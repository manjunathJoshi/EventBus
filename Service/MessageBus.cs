using EventBus.Interface;
using System.Collections.Concurrent;
using System.Reflection;

namespace EventBus.Service
{
    public class MessageBus : IMessageBus
    {

        private readonly ConcurrentDictionary<string, List<Func<object, Task>>> _subscribers = new();


        public async Task PublishAsync(string topic, object data)
        {
            if (_subscribers.TryGetValue(topic, out var handlers))
            {
                List<Func<object, Task>> snapshot;
                lock (handlers)
                {
                    snapshot = handlers.ToList();
                }

                var handlerSnapShot = handlers.ToArray();
                foreach (var handler in snapshot)
                {
                    try
                    {
                        await handler(data);
                        Console.WriteLine(handler.GetMethodInfo().Name + "---------------->");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[EventBus Error] {ex.Message}");
                    }
                }
            }
        }

        public void Subscribe(string topic, Func<object, Task> handler)
        {
            var list = _subscribers.GetOrAdd(topic, _ => new List<Func<object, Task>>());
            lock (list)
            {
                list.Add(handler);
            }
        }

    }
}
