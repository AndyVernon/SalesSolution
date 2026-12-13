using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Sales.Contracts;
using Sales.Contracts.DTO;
using SalesProcessing.Api.Controllers;
using SalesProcessing.Api.Interfaces;

namespace SalesSolution.Tests;

[TestClass]
public class SalesControllerTests
{
    [TestMethod]
    public async Task DailySalesGetMapsRecordsAndReturnsOk()
    {
        var saleId = Guid.NewGuid();
        var request = new SalesProcessing.Api.Models.DailySalesRequest
        {
            CustomerId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 31)
        };
        var sales = new List<DailySales>
        {
            new() { Id = saleId, CustomerId = request.CustomerId, BranchId = request.BranchId,
                Date = new DateTime(2026, 1, 10), Amount = 125.50m }
        };
        var controller = CreateController(new StubSalesService { DailySales = sales });

        var result = await controller.DailySales(request, CancellationToken.None);

        var ok = result.Result as OkObjectResult;
        Assert.IsNotNull(ok);
        var response = ok.Value as SalesProcessing.Api.Models.DailySalesResponse;
        Assert.IsNotNull(response);
        Assert.AreEqual(1, response.SalesRecords.Count());
        Assert.AreEqual(saleId, response.SalesRecords.Single().Id);
    }

    [TestMethod]
    public async Task AddDailySalesReturnsCreated()
    {
        var controller = CreateController(new StubSalesService());

        var result = await controller.DailySales(new DailySalesDTO(), CancellationToken.None);

        var status = result as StatusCodeResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status201Created, status.StatusCode);
    }

    [TestMethod]
    public async Task AddDailySalesReturnsInternalServerErrorWhenServiceThrows()
    {
        var controller = CreateController(new StubSalesService { Exception = new InvalidOperationException("failure") });

        var result = await controller.DailySales(new DailySalesDTO(), CancellationToken.None);

        var status = result as ObjectResult;
        Assert.IsNotNull(status);
        Assert.AreEqual(StatusCodes.Status500InternalServerError, status.StatusCode);
    }

    private static SalesController CreateController(ISalesService service)
    {
        return new SalesController(service, NullLogger<SalesController>.Instance);
    }

    private sealed class StubSalesService : ISalesService
    {
        public List<DailySales>? DailySales { get; init; }
        public Exception? Exception { get; init; }

        public Task<List<DailySales>> GetDailySalesAsync(Guid customerId, Guid branchId, DateTime startDate,
            DateTime endDate, CancellationToken cancellationToken = default) =>
            Task.FromResult(DailySales ?? []);

        public Task AddDailySalesAsync(DailySalesDTO dailySales, CancellationToken cancellationToken = default) =>
            Exception is null ? Task.CompletedTask : throw Exception;

        public Task<WeeklySales> UpsertWeeklySalesAsync(DailySalesDTO dailySales,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new WeeklySales());
    }
}
