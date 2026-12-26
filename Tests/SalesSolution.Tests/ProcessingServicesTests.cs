using Microsoft.EntityFrameworkCore;
using Sales.Contracts;
using Sales.Contracts.DTO;
using SalesProcessing.Api.Context;
using SalesProcessing.Api.Services;

namespace SalesSolution.Tests;

[TestClass]
public class ProcessingServicesTests
{
    [TestMethod]
    public async Task ReferenceServiceAddCustomerPersistsCustomer()
    {
        await using var context = CreateContext();
        var service = new ReferenceService(context);

        var customer = await service.AddCustomer("Customer 1");

        Assert.AreEqual("Customer 1", customer.Name);
        Assert.AreEqual(1, await context.Customers.CountAsync());
    }

    [TestMethod]
    public async Task ReferenceServiceRejectsBlankCustomerName()
    {
        await using var context = CreateContext();
        var service = new ReferenceService(context);

        await Assert.ThrowsExactlyAsync<ArgumentException>(() => service.AddCustomer("  "));
    }

    [TestMethod]
    public async Task ReferenceServiceAddBranchRejectsUnknownCustomer()
    {
        await using var context = CreateContext();
        var service = new ReferenceService(context);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() =>
            service.AddBranch("Branch 1", Guid.NewGuid()));
    }

    [TestMethod]
    public async Task SalesServiceAddDailySalesPersistsRecord()
    {
        await using var context = CreateContext();
        var service = new SalesService(context);
        var dto = new DailySalesDTO
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            SalesDate = new DateTime(2026, 1, 10),
            Amount = 42.25m,
            SubmissionDate = new DateTime(2026, 1, 11)
        };

        await service.AddDailySalesAsync(dto);

        var record = await context.DailySales.SingleAsync();
        Assert.AreEqual(dto.Id, record.Id);
        Assert.AreEqual(dto.Amount, record.Amount);
    }

    [TestMethod]
    public async Task SalesServiceUpsertWeeklySalesAddsToExistingAmount()
    {
        await using var context = CreateContext();
        var customerId = Guid.NewGuid();
        var branchId = Guid.NewGuid();
        var salesDate = new DateTime(2026, 1, 7);
        context.WeeklySales.Add(new WeeklySales
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            BranchId = branchId,
            YearNumber = System.Globalization.ISOWeek.GetYear(salesDate),
            WeekNumber = System.Globalization.ISOWeek.GetWeekOfYear(salesDate),
            Amount = 10m
        });
        await context.SaveChangesAsync();
        var service = new SalesService(context);

        var result = await service.UpsertWeeklySalesAsync(new DailySalesDTO
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            BranchId = branchId,
            SalesDate = salesDate,
            Amount = 5m
        });

        Assert.AreEqual(15m, result.Amount);
        Assert.AreEqual(1, await context.WeeklySales.CountAsync());
    }

    private static SalesDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new SalesDbContext(options);
    }
}
