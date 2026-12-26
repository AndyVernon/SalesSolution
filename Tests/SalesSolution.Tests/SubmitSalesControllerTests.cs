using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using SalesSubmission.Api.Controllers;
using SalesSubmission.Api.Models;
using SalesSubmission.Api.Services;

namespace SalesSolution.Tests;

[TestClass]
public class SubmitSalesControllerTests
{
    [TestMethod]
    public async Task SubmitSalesReturnsAcceptedWithServiceResponse()
    {
        var expected = new BaseResponse { MessageId = "message-123" };
        var controller = CreateController(new StubSubmitSalesService { Response = expected });
        var request = new SalesRequest();

        var result = await controller.SubmitSalesAsync(request, CancellationToken.None);

        var status = result.Result as ObjectResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status202Accepted, status.StatusCode);
        Assert.AreSame(expected, status.Value);
    }

    [TestMethod]
    public async Task SubmitSalesReturnsBadRequestForNullRequest()
    {
        var controller = CreateController(new StubSubmitSalesService());

        var result = await controller.SubmitSalesAsync(null!, CancellationToken.None);

        var status = result.Result as StatusCodeResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status400BadRequest, status.StatusCode);
    }

    [TestMethod]
    public async Task SubmitSalesReturnsInternalServerErrorWhenServiceThrows()
    {
        var controller = CreateController(new StubSubmitSalesService { Exception = new InvalidOperationException("failure") });

        var result = await controller.SubmitSalesAsync(new SalesRequest(), CancellationToken.None);

        var status = result.Result as StatusCodeResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status500InternalServerError, status.StatusCode);
    }

    private static SubmitSalesController CreateController(ISubmitSalesService service)
    {
        return new SubmitSalesController(service, NullLogger<SubmitSalesController>.Instance);
    }

    private sealed class StubSubmitSalesService : ISubmitSalesService
    {
        public BaseResponse? Response { get; init; }
        public Exception? Exception { get; init; }

        public Task<BaseResponse> SubmitSalesAsync(SalesRequest salesRequest, CancellationToken cancellationToken)
        {
            if (Exception is not null)
                throw Exception;

            return Task.FromResult(Response ?? new BaseResponse());
        }
    }
}
