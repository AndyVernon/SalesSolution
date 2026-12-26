using System.Net;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using WeeklySalesProcessor.Function;

namespace WeeklySalesProcessor.Function.Tests;

[TestClass]
public class ProcessWeeklySalesTests
{
    [TestMethod]
    public async Task RunPostsMessageBodyToConfiguredEndpoint()
    {
        const string body = "{\"customerId\":\"1\"}";
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SalesProcessing:SubmitWeeklySalesEndpoint"] = "https://sales.example/api/weekly"
            })
            .Build();
        var processor = new ProcessWeeklySales(
            new StubHttpClientFactory(handler),
            configuration,
            NullLogger<ProcessWeeklySales>.Instance);
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString(body),
            messageId: "message-1");

        await processor.Run(message);

        Assert.AreEqual(HttpMethod.Post, handler.Method);
        Assert.AreEqual("https://sales.example/api/weekly", handler.RequestUri?.OriginalString);
        Assert.AreEqual("application/json", handler.ContentType);
        Assert.AreEqual(body, handler.RequestBody);
    }

    [TestMethod]
    public async Task RunThrowsWhenEndpointIsNotConfigured()
    {
        var processor = new ProcessWeeklySales(
            new StubHttpClientFactory(new StubHttpMessageHandler(HttpStatusCode.OK)),
            new ConfigurationBuilder().Build(),
            NullLogger<ProcessWeeklySales>.Instance);
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString("{}"),
            messageId: "message-1");

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => processor.Run(message));
    }

    [TestMethod]
    public async Task RunThrowsWhenEndpointReturnsFailure()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.InternalServerError);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["SalesProcessing:SubmitWeeklySalesEndpoint"] = "https://sales.example/api/weekly"
            })
            .Build();
        var processor = new ProcessWeeklySales(
            new StubHttpClientFactory(handler),
            configuration,
            NullLogger<ProcessWeeklySales>.Instance);
        var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
            body: BinaryData.FromString("{}"),
            messageId: "message-1");

        await Assert.ThrowsExactlyAsync<HttpRequestException>(() => processor.Run(message));
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name)
        {
            Assert.AreEqual("SalesProcessing", name);
            return new HttpClient(handler);
        }
    }

    private sealed class StubHttpMessageHandler(HttpStatusCode statusCode) : HttpMessageHandler
    {
        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? ContentType { get; private set; }
        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            RequestUri = request.RequestUri;
            ContentType = request.Content?.Headers.ContentType?.MediaType;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(statusCode);
        }
    }
}
