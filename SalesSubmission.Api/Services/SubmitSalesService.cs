using Sales.Contracts;
using System.Text.Json;
using SalesSubmission.Api.Models;
using Azure.Messaging.ServiceBus;
using Sales.Contracts.DTO;

namespace SalesSubmission.Api.Services
{
    public interface ISubmitSalesService
    {
        Task<BaseResponse> SubmitSalesAsync(SalesRequest salesRequest, CancellationToken cancellationToken);
    }

    public class SubmitSalesService : ISubmitSalesService
    {
        private readonly ServiceBusSender _sender;
        private readonly ILogger<SubmitSalesService> _logger;

        public SubmitSalesService(ServiceBusSender sender, ILogger<SubmitSalesService> logger)
        {
            _sender = sender;
            _logger = logger;
        }

        public async Task<BaseResponse> SubmitSalesAsync(SalesRequest salesRequest, CancellationToken cancellationToken)
        {
            var sale = new DailySalesDTO
            {
                Id = Guid.NewGuid(),
                SalesDate = salesRequest.Date,
                CustomerId = salesRequest.CustomerId,
                BranchId = salesRequest.BranchId,
                Amount = salesRequest.Amount,
                SubmissionDate = DateTime.UtcNow
            };

            var messageId = Guid.NewGuid().ToString();
            var serviceBusMessage = new ServiceBusMessage(BinaryData.FromString(JsonSerializer.Serialize(sale)))
            {
                MessageId = messageId
            };
            await _sender.SendMessageAsync(serviceBusMessage, cancellationToken: cancellationToken);
                
            _logger.LogInformation(
                "Queued sales submission to Service Bus. MessageId: {MessageId}, InsertedTime: {InsertedTime}",
                messageId, DateTime.UtcNow);

            return new BaseResponse
            {
                MessageId = messageId
            };  
        }
    }
}
