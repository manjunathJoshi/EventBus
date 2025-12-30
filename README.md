# EventBus

A lightweight, in-memory event bus implementation for .NET 8.0 with dynamic C# code execution capabilities. This project provides a RESTful API for publishing events and subscribing to topics with runtime-compiled C# handlers. Subscriptions are persisted to SQL Server and automatically loaded on application startup.

## 🚀 Features

- **Topic-based Pub/Sub**: Publish events to topics and subscribe with multiple handlers
- **Dynamic Code Execution**: Subscribe to events using C# code strings that are compiled and executed at runtime
- **Persistent Subscriptions**: Subscriptions are stored in SQL Server and automatically restored on startup
- **RESTful API**: Simple HTTP endpoints for publishing and subscribing
- **Swagger/OpenAPI**: Built-in API documentation and testing interface
- **Thread-Safe**: Concurrent dictionary-based implementation for safe multi-threaded access
- **HTTP Support**: Make HTTP calls from within dynamic code handlers
- **JSON Serialization**: Built-in support for JSON serialization in dynamic code
- **Docker Support**: Containerized deployment ready
- **Error Handling**: Graceful error handling for event handlers with validation

## 📋 Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (or SQL Server Express/LocalDB)
- (Optional) Docker for containerized deployment

## 🛠️ Getting Started

### Configuration

1. **Set up the connection string** in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventBus;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

2. **Database migrations** are automatically applied on startup.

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

Subscribe to a topic with a C# code string that will be executed when events are published. The code is validated before being saved to the database.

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
Successfully saved, compiled and subscribed code to topic: 'user.created'
```

**Error Response:**
```json
{
  "error": "Code validation failed: Compilation errors: ..."
}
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

```json
POST /api/EventBus/subscribe-dynamic
{
  "topic": "order.placed",
  "codeString": "Console.WriteLine($\"Order placed: {Data}\");"
}
```

Publish an event:

```json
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

### Example 2: JSON Serialization

Subscribe with JSON serialization:

```json
POST /api/EventBus/subscribe-dynamic
{
  "topic": "payment.processed",
  "codeString": "var json = JsonSerializer.Serialize(Data); Console.WriteLine($\"Payment processed: {json}\");"
}
```

### Example 3: HTTP Call Handler

Subscribe with HTTP webhook call:

```json
POST /api/EventBus/subscribe-dynamic
{
  "topic": "webhook.notify",
  "codeString": "using (var client = new HttpClient()) { var json = JsonSerializer.Serialize(Data); var content = new StringContent(json, System.Text.Encoding.UTF8, \"application/json\"); var response = await client.PostAsync(\"https://httpbin.org/post\", content); var result = await response.Content.ReadAsStringAsync(); Console.WriteLine($\"Status: {response.StatusCode}\"); Console.WriteLine($\"Response: {result}\"); }"
}
```

**Single-line version (for easier copy-paste):**
```json
{
  "topic": "webhook.notify",
  "codeString": "using (var client = new HttpClient()) { var json = JsonSerializer.Serialize(Data); var content = new StringContent(json, System.Text.Encoding.UTF8, \"application/json\"); var response = await client.PostAsync(\"https://httpbin.org/post\", content); var result = await response.Content.ReadAsStringAsync(); Console.WriteLine($\"Status: {response.StatusCode}\"); Console.WriteLine($\"Response: {result}\"); }"
}
```

### Example 4: HTTP GET Request

```json
POST /api/EventBus/subscribe-dynamic
{
  "topic": "test.http",
  "codeString": "using (var client = new HttpClient()) { var response = await client.GetAsync(\"https://jsonplaceholder.typicode.com/posts/1\"); var result = await response.Content.ReadAsStringAsync(); Console.WriteLine($\"HTTP Status: {response.StatusCode}\"); Console.WriteLine($\"Response: {result}\"); }"
}
```

### Example 5: Multiple Subscribers

You can subscribe multiple handlers to the same topic:

```json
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

## 📝 Code String Guidelines

### Supported Features

- **Console Output**: `Console.WriteLine(...)`
- **JSON Serialization**: `JsonSerializer.Serialize(Data)`
- **HTTP Calls**: `HttpClient` for GET, POST, PUT, DELETE requests
- **Async/Await**: Full support for asynchronous operations
- **String Interpolation**: `$"Message: {variable}"`
- **Event Data**: Access event payload via `Data` variable

### Important Notes

1. **Using Statements**: Use traditional `using` blocks instead of `using var`:
   ```csharp
   // ✅ Correct
   using (var client = new HttpClient()) { ... }
   
   // ❌ Incorrect (not supported in scripts)
   using var client = new HttpClient();
   ```

2. **Semicolons**: All statements must end with semicolons.

3. **JSON Escaping**: When sending code strings in JSON, escape quotes properly:
   ```json
   "codeString": "Console.WriteLine(\"Hello\");"
   ```

4. **Multi-line Code**: Use `\n` for line breaks in JSON strings.

5. **Available Namespaces**: The following are automatically imported:
   - `System`
   - `System.Threading.Tasks`
   - `System.Text.Json`
   - `System.Net.Http`
   - `System.Text`

## 🏗️ Architecture

### Components

- **`MessageBus`**: Core service implementing the pub/sub pattern using `ConcurrentDictionary` for thread-safe operations
- **`DynamicSubscriptionService`**: Handles subscription validation, persistence, and dynamic code execution
- **`SubscriptionDbContext`**: Entity Framework Core context for persisting subscriptions
- **`SubscriptionBootstrapper`**: Loads persisted subscriptions from database on startup
- **`EventBusController`**: REST API controller handling HTTP requests
- **`ScriptGlobals`**: Provides event data to dynamically executed C# scripts
- **`IMessageBus`**: Interface defining the message bus contract

### How It Works

1. **Subscription**: When you subscribe to a topic with a code string:
   - The C# code is validated and compiled using `Microsoft.CodeAnalysis.CSharp.Scripting`
   - If validation passes, the subscription is saved to SQL Server
   - The compiled handler is registered in-memory in the message bus

2. **Persistence**: Subscriptions are stored in the `DynamicSubscriptions` table with:
   - Topic name
   - Code string
   - Active status
   - Creation timestamp

3. **Startup**: On application startup:
   - Database migrations are automatically applied
   - All active subscriptions are loaded from the database
   - Handlers are registered in the message bus

4. **Publishing**: When an event is published:
   - All handlers subscribed to that topic are executed asynchronously
   - Each handler receives the event payload as `Data` in the script context
   - Errors in individual handlers don't affect other handlers

5. **Execution**: Dynamic code runs with access to:
   - `Data`: The event payload (object)
   - All imported namespaces (System, System.Net.Http, etc.)
   - Full C# scripting capabilities

## 🔒 Security Considerations

⚠️ **Important**: This project allows execution of arbitrary C# code at runtime. In production environments, you should:

- **Authentication & Authorization**: Implement proper authentication and authorization for API endpoints
- **Code Validation**: The system validates code before saving, but consider additional sanitization
- **Timeouts**: Consider implementing code execution timeouts to prevent long-running scripts
- **Resource Limits**: Implement resource limits (memory, CPU) for script execution
- **Sandboxing**: Use a sandboxed execution environment for untrusted code
- **Audit Logging**: Log all code executions, subscriptions, and publications for security auditing
- **Network Restrictions**: Consider restricting HTTP calls to specific domains/IPs
- **Input Validation**: Validate and sanitize all inputs before processing

## 📦 Dependencies

- **Microsoft.CodeAnalysis.CSharp.Scripting** (4.8.0): Runtime C# code compilation and execution
- **Microsoft.CodeAnalysis.Scripting.Common** (4.8.0): Common scripting functionality
- **Microsoft.EntityFrameworkCore** (8.0.22): ORM for database operations
- **Microsoft.EntityFrameworkCore.SqlServer** (8.0.22): SQL Server provider
- **Microsoft.EntityFrameworkCore.Tools** (8.0.22): EF Core tooling
- **Swashbuckle.AspNetCore** (6.6.2): Swagger/OpenAPI documentation

## 🧪 Testing

You can test the API using:

1. **Swagger UI**: Available at `/swagger` when running in Development mode
2. **HTTP Client**: Use the provided `EventBus.http` file with REST Client extensions
3. **cURL** or **Postman**: Standard HTTP tools

### Example cURL Commands

**Subscribe:**
```bash
curl -X POST "https://localhost:5267/api/EventBus/subscribe-dynamic" \
  -H "Content-Type: application/json" \
  -d "{\"topic\":\"test\",\"codeString\":\"Console.WriteLine(Data);\"}"
```

**Publish:**
```bash
curl -X POST "https://localhost:5267/api/EventBus/publish" \
  -H "Content-Type: application/json" \
  -d "{\"topic\":\"test\",\"payload\":{\"message\":\"Hello World\"}}"
```

## 📝 Project Structure

```
EventBus/
├── Controllers/
│   └── EventBusController.cs          # API endpoints
├── Data/
│   ├── SubscriptionDbContext.cs      # EF Core DbContext
│   └── DatabaseMigrator.cs           # Database migration helper
├── Extensions/
│   └── ServiceCollectionExtensions.cs # Service registration extensions
├── Interface/
│   └── IMessageBus.cs                # Message bus interface
├── Migrations/
│   └── [Migration files]             # EF Core migrations
├── Models/
│   ├── DynamicSubscription.cs        # Subscription entity model
│   └── Requests.cs                   # API request models
├── Service/
│   ├── DynamicSubscriptionService.cs # Subscription management service
│   ├── MessageBus.cs                 # Core event bus implementation
│   ├── ScriptGlobals.cs              # Script execution context
│   └── SubscriptionBootstrapper.cs   # Startup subscription loader
├── Program.cs                        # Application entry point
├── Dockerfile                        # Docker configuration
└── EventBus.csproj                   # Project file
```

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is open source and available under the MIT License.

## 🙏 Acknowledgments

- Built with [.NET 8.0](https://dotnet.microsoft.com/)
- Uses [Microsoft.CodeAnalysis (Roslyn)](https://github.com/dotnet/roslyn) for dynamic code execution
- API documentation powered by [Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- Database persistence with [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
