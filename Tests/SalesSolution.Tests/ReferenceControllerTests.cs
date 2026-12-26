using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Sales.Contracts;
using SalesProcessing.Api.Controllers;
using SalesProcessing.Api.Interfaces;
using SalesProcessing.Api.Models;

namespace SalesSolution.Tests;

[TestClass]
public class ReferenceControllerTests
{
    [TestMethod]
    public async Task CustomersReturnsOkWithServiceResult()
    {
        var expected = new DropDownResponse
        {
            Items = [new DropDownResponseItem { Key = Guid.NewGuid().ToString(), Text = "Customer 1" }]
        };
        var controller = CreateController(new StubReferenceService { Customers = expected });

        var result = await controller.Customers();

        var ok = result.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        Assert.AreSame(expected, ok.Value);
    }

    [TestMethod]
    public async Task CustomersReturnsNotFoundWhenServiceReturnsNull()
    {
        var controller = CreateController(new StubReferenceService { Customers = null });

        var result = await controller.Customers();

        Assert.IsInstanceOfType<NotFoundObjectResult>(result.Result);
    }

    [TestMethod]
    public async Task AddCustomerReturnsBadRequestForBlankName()
    {
        var controller = CreateController(new StubReferenceService());

        var result = await controller.Customer("  ");

        Assert.IsInstanceOfType<BadRequestObjectResult>(result.Result);
    }

    [TestMethod]
    public async Task AddBranchReturnsNotFoundWhenCustomerDoesNotExist()
    {
        var controller = CreateController(new StubReferenceService { Customer = null });

        var result = await controller.Branch("Main", Guid.NewGuid());

        Assert.IsInstanceOfType<NotFoundObjectResult>(result.Result);
    }

    [TestMethod]
    public async Task AddCustomerReturnsInternalServerErrorWhenServiceThrows()
    {
        var controller = CreateController(new StubReferenceService { Exception = new InvalidOperationException("failure") });

        var result = await controller.Customer("Customer 1");

        var status = result.Result as ObjectResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status500InternalServerError, status.StatusCode);
    }

    private static ReferenceController CreateController(IReferenceService service)
    {
        return new ReferenceController(service, NullLogger<ReferenceController>.Instance);
    }

    private sealed class StubReferenceService : IReferenceService
    {
        public DropDownResponse? Customers { get; init; }
        public CustomerReference? Customer { get; init; }
        public Exception? Exception { get; init; }

        public Task<CustomerReference?> GetCustomerByIdAsync(Guid id) =>
            Exception is null ? Task.FromResult(Customer) : throw Exception;

        public Task<DropDownResponse> GetCustomersAsync(CancellationToken cancellationToken = default) =>
            Exception is null ? Task.FromResult(Customers!) : throw Exception;

        public Task<BranchReference?> GetBranchByIdAsync(Guid id) => Task.FromResult<BranchReference?>(null);
        public Task<DropDownResponse> GetBranchesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new DropDownResponse());

        public Task<CustomerReference> AddCustomer(string customerName) =>
            Exception is null
                ? Task.FromResult(new CustomerReference { Id = Guid.NewGuid(), Name = customerName })
                : throw Exception;

        public Task<BranchReference> AddBranch(string branchName, Guid customerId) =>
            Task.FromResult(new BranchReference
            {
                Id = Guid.NewGuid(),
                Name = branchName,
                CustomerId = customerId,
                Customer = new CustomerReference { Id = customerId, Name = "Customer" }
            });
    }
}
