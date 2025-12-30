# EventBus

A lightweight, in-memory event bus implementation for .NET 8.0 with dynamic C# code execution capabilities. This project provides a RESTful API for publishing events and subscribing to topics with runtime-compiled C# handlers.

## 🚀 Features

- **Topic-based Pub/Sub**: Publish events to topics and subscribe with multiple handlers
- **Dynamic Code Execution**: Subscribe to events using C# code strings that are compiled and executed at runtime
- **RESTful API**: Simple HTTP endpoints for publishing and subscribing
- **Swagger/OpenAPI**: Built-in API documentation and testing interface
- **Thread-Safe**: Concurrent dictionary-based implementation for safe multi-threaded access
- **Docker Support**: Containerized deployment ready
- **Error Handling**: Graceful error handling for event handlers

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) Docker for containerized deployment

## 🛠️ Getting Started

### Running Locally

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd EventBus
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access Swagger UI**
   - Navigate to `https://localhost:5267/swagger` (or the port shown in your console)
   - The Swagger UI provides an interactive interface to test the API

### Using Docker

1. **Build the Docker image**
   ```bash
   docker build -t eventbus .
   ```

2. **Run the container**
   ```bash
   docker run -p 8080:8080 eventbus
   ```

## 📚 API Endpoints

### Subscribe to a Topic (Dynamic Code)

Subscribe to a topic with a C# code string that will be executed when events are published.

**Endpoint:** `POST /api/EventBus/subscribe-dynamic`

**Request Body:**
```json
{
  "topic": "user.created",
  "codeString": "Console.WriteLine($\"User created: {Data}\");"
}
```

**Response:**
```
Successfully compiled and subscribed code to topic: 'user.created'
```

### Publish an Event

Publish an event to a specific topic. All subscribers to that topic will receive the event.

**Endpoint:** `POST /api/EventBus/publish`

**Request Body:**
```json
{
  "topic": "user.created",
  "payload": {
    "userId": 123,
    "username": "john.doe",
    "email": "john@example.com"
  }
}
```

**Response:**
```
Event published.
```

## 💡 Usage Examples

### Example 1: Simple Logging Handler

Subscribe to log events:

```bash
POST /api/EventBus/subscribe-dynamic
{
  "topic": "order.placed",
  "codeString": "Console.WriteLine($\"Order placed: {Data}\");"
}
```

Publish an event:

```bash
POST /api/EventBus/publish
{
  "topic": "order.placed",
  "payload": {
    "orderId": "ORD-12345",
    "amount": 99.99,
    "customerId": 456
  }
}
```

### Example 2: Data Processing Handler

Subscribe with data processing logic:

```bash
POST /api/EventBus/subscribe-dynamic
{
  "topic": "payment.processed",
  "codeString": @"
    var json = System.Text.Json.JsonSerializer.Serialize(Data);
    Console.WriteLine($""Payment processed: {json}"");
    // Add your custom processing logic here
  "
}
```

### Example 3: Multiple Subscribers

You can subscribe multiple handlers to the same topic:

```bash
# First subscriber
POST /api/EventBus/subscribe-dynamic
{
  "topic": "notification.send",
  "codeString": "Console.WriteLine($\"Sending email: {Data}\");"
}

# Second subscriber
POST /api/EventBus/subscribe-dynamic
{
  "topic": "notification.send",
  "codeString": "Console.WriteLine($\"Sending SMS: {Data}\");"
}

# Both handlers will execute when publishing to 'notification.send'
POST /api/EventBus/publish
{
  "topic": "notification.send",
  "payload": { "message": "Hello World" }
}
```

## 🏗️ Architecture

### Components

- **`MessageBus`**: Core service implementing the pub/sub pattern using `ConcurrentDictionary` for thread-safe operations
- **`EventBusController`**: REST API controller handling HTTP requests
- **`ScriptGlobals`**: Provides event data to dynamically executed C# scripts
- **`IMessageBus`**: Interface defining the message bus contract

### How It Works

1. **Subscription**: When you subscribe to a topic with a code string, the C# code is compiled using `Microsoft.CodeAnalysis.CSharp.Scripting`
2. **Storage**: The compiled handler is stored in a thread-safe dictionary keyed by topic name
3. **Publishing**: When an event is published, all handlers subscribed to that topic are executed asynchronously
4. **Execution**: Each handler receives the event payload as `Data` in the script context

## 🔒 Security Considerations

⚠️ **Important**: This project allows execution of arbitrary C# code at runtime. In production environments, you should:

- Implement authentication and authorization
- Validate and sanitize code strings before execution
- Consider code execution timeouts
- Implement resource limits (memory, CPU)
- Use a sandboxed execution environment
- Audit and log all code executions

## 📦 Dependencies

- **Microsoft.CodeAnalysis.CSharp.Scripting** (5.0.0): Runtime C# code compilation and execution
- **Swashbuckle.AspNetCore** (6.6.2): Swagger/OpenAPI documentation

## 🧪 Testing

You can test the API using:

1. **Swagger UI**: Available at `/swagger` when running in Development mode
2. **HTTP Client**: Use the provided `EventBus.http` file with REST Client extensions
3. **cURL** or **Postman**: Standard HTTP tools

## 📝 Project Structure

```
EventBus/
├── Controllers/
│   └── EventBusController.cs    # API endpoints
├── Interface/
│   └── IMessageBus.cs           # Message bus interface
├── Models/
│   └── Requests.cs              # Request models
├── Service/
│   ├── MessageBus.cs            # Core event bus implementation
│   └── ScriptGlobals.cs         # Script execution context
├── Program.cs                    # Application entry point
├── Dockerfile                    # Docker configuration
└── EventBus.csproj              # Project file
```

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is open source and available under the MIT License.

## 🙏 Acknowledgments

- Built with [.NET 8.0](https://dotnet.microsoft.com/)
- Uses [Microsoft.CodeAnalysis](https://github.com/dotnet/roslyn) for dynamic code execution
- API documentation powered by [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)

