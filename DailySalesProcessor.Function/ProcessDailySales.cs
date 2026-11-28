using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

namespace DailySalesProcessor.Function;

public class ProcessDailySales
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProcessDailySales> _logger;

    public ProcessDailySales(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<ProcessDailySales> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    [Function(nameof(ProcessDailySales))]
    public async Task Run(
        [ServiceBusTrigger(
            "sales-submissions", 
            "daily-sales", 
            Connection = "AzureServiceBus")] 
    ServiceBusReceivedMessage message)
    {
        _logger.LogInformation("Processing service bus message: {MessageId} for daily sales", message.MessageId);
        var client = _httpClientFactory.CreateClient("SalesProcessing");
        var endpoint = _configuration["SalesProcessing:SubmitDailySalesEndpoint"];
        using var content = new StringContent(
            message.Body.ToString(),
            Encoding.UTF8,
            "application/json");
        using var response = await client.PostAsync(endpoint, content);
        response.EnsureSuccessStatusCode();
    }
}