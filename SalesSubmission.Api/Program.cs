using SalesSubmission.Api.Services;
using Azure.Messaging.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ISubmitSalesService, SubmitSalesService>();

// Add services for service bus
var serviceBusConnection = builder.Configuration.GetConnectionString("AzureServiceBus")
    ?? throw new InvalidOperationException("AzureServiceBus is not configured.");
var topicName = builder.Configuration["ServiceBus:TopicName"]
    ?? throw new InvalidOperationException("ServiceBus:TopicName is not configured.");

builder.Services.AddSingleton(_ => new ServiceBusClient(serviceBusConnection));
builder.Services.AddSingleton(sp => sp.GetRequiredService<ServiceBusClient>().CreateSender(topicName));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
