using Azure.Monitor.OpenTelemetry.Exporter;
using Azure.Storage.Blobs;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using Sales.DataImport;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
builder.Services.AddSingleton<IReferenceImportService, ReferenceImportService>();

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

var storageConnection = builder.Configuration["StorageConnection"]
    ?? throw new InvalidOperationException("StorageConnection environment variable is not set.");

builder.Services.AddAzureClients(clients =>
{
    clients.AddBlobServiceClient(storageConnection);
});
builder.Services.AddSingleton<ICustomerImportArchive, CustomerImportArchive>();

builder.Build().Run();
