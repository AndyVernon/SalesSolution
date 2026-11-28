using SalesSubmission.Api.Services;
using Azure.Storage.Queues;
using Azure.Messaging.ServiceBus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ISubmitSalesService, SubmitSalesService>();

// Queue settings can be removed.
var storageConnection = builder.Configuration.GetConnectionString("AzureStorage") 
    ?? throw new InvalidOperationException("StorageConnection is not configured.");
var dailySalesSubmission = builder.Configuration["QueueSettings:Queues:DailySalesSubmission"]
    ?? throw new InvalidOperationException("QueueSettings:Queues:DailySalesSubmission is not configured.");
var queueOptions = new QueueClientOptions(QueueClientOptions.ServiceVersion.V2026_06_06);
builder.Services.AddSingleton(_ => new QueueClient(storageConnection, dailySalesSubmission, queueOptions));

// Add services for service bus
var serviceBusConnection = builder.Configuration.GetConnectionString("AzureServiceBus")
    ?? throw new InvalidOperationException("AzureServiceBus is not configured.");
builder.Services.AddSingleton(_ => new ServiceBusClient(serviceBusConnection));
builder.Services.AddSingleton(sp => sp.GetRequiredService<ServiceBusClient>().CreateSender("sales-submissions"));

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
