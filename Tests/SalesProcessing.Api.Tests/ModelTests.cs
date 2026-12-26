using System.ComponentModel.DataAnnotations;
using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Tests;

[TestClass]
public class ModelTests
{
    [TestMethod]
    public void DailySalesRequestWithValuesPassesValidation()
    {
        var request = new DailySalesRequest
        {
            CustomerId = Guid.NewGuid(),
            BranchId = Guid.NewGuid(),
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 1, 31)
        };

        var results = new List<ValidationResult>();
        var context = new ValidationContext(request);

        Assert.IsTrue(Validator.TryValidateObject(request, context, results, validateAllProperties: true));
        Assert.AreEqual(0, results.Count);
    }

    [TestMethod]
    public void DailySalesResponseStartsWithEmptySalesRecords()
    {
        var response = new DailySalesResponse();

        Assert.IsNotNull(response.SalesRecords);
        Assert.AreEqual(0, response.SalesRecords.Count());
    }

    [TestMethod]
    public void DailySalesRecordPreservesValues()
    {
        var id = Guid.NewGuid();
        var salesDate = new DateTime(2026, 1, 10);
        var record = new DailySalesRecord
        {
            Id = id,
            SalesDate = salesDate,
            Amount = 42.25m
        };

        Assert.AreEqual(id, record.Id);
        Assert.AreEqual(salesDate, record.SalesDate);
        Assert.AreEqual(42.25m, record.Amount);
    }
}
