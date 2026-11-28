using Azure.Messaging.ServiceBus;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

namespace WeeklySalesProcessor.Function;

public class ProcessWeeklySales
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProcessWeeklySales> _logger;

    public ProcessWeeklySales(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<ProcessWeeklySales> logger)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    [Function(nameof(ProcessWeeklySales))]
    public async Task Run(
        [ServiceBusTrigger(
            "sales-submissions",
            "weekly-sales",
            Connection = "AzureServiceBus")]
        ServiceBusReceivedMessage message)
    {
        _logger.LogInformation(
            "Processing service bus message: {MessageId} for weekly sales",
            message.MessageId);

        var client = _httpClientFactory.CreateClient("SalesProcessing");
        var endpoint = _configuration["SalesProcessing:SubmitWeeklySalesEndpoint"]
            ?? throw new InvalidOperationException(
                "SalesProcessing:SubmitWeeklySalesEndpoint is not configured.");

        using var content = new StringContent(
            message.Body.ToString(),
            Encoding.UTF8,
            "application/json");
        using var response = await client.PostAsync(endpoint, content);
        response.EnsureSuccessStatusCode();
    }
}