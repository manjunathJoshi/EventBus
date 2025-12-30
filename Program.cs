using EventBus.Service;
using EventBus.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register all EventBus-related services (storage + bus + dynamic handlers)
builder.Services.AddEventBus(builder.Configuration);

var app = builder.Build();

// Initialize database and load subscriptions
await SubscriptionBootstrapper.InitializeAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
