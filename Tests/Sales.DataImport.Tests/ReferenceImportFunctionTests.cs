using System.Text;
using ClosedXML.Excel;
using Microsoft.Extensions.Logging.Abstractions;

namespace Sales.DataImport.Tests;

[TestClass]
public class ReferenceImportFunctionTests
{
    [TestMethod]
    public async Task CustomersImportFunctionPassesCsvRowsToCustomerService()
    {
        const string csv = "Name,OldReference\r\nNorth,customer-1\r\n\"South, Inc.\",customer-2\r\n";
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
        var importService = new StubReferenceImportService();
        var customerImportArchive = new StubCustomerImportArchive();
        var function = new CustomersImportFunction(
            NullLogger<CustomersImportFunction>.Instance,
            importService,
            customerImportArchive);

        await function.Run(stream, "customers.csv");

        Assert.AreEqual(2, importService.CustomerRows?.Count);
        Assert.AreEqual("North", importService.CustomerRows?[0]["Name"]);
        Assert.AreEqual("South, Inc.", importService.CustomerRows?[1]["Name"]);
        Assert.IsNull(importService.BranchRows);
    }

    [TestMethod]
    public async Task BranchesImportFunctionPassesExcelRowsToBranchService()
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.AddWorksheet("Branches");
        worksheet.Cell(1, 1).Value = "Name";
        worksheet.Cell(1, 2).Value = "CustomerId";
        worksheet.Cell(2, 1).Value = "North";
        worksheet.Cell(2, 2).Value = "customer-1";
        worksheet.Cell(3, 1).Value = "South";
        worksheet.Cell(3, 2).Value = "customer-2";
        await using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        stream.Position = 0;
        var importService = new StubReferenceImportService();
        var function = new BranchesImportFunction(
            NullLogger<BranchesImportFunction>.Instance,
            importService);

        await function.Run(stream, "branches.xlsx");

        Assert.AreEqual(2, importService.BranchRows?.Count);
        Assert.AreEqual("North", importService.BranchRows?[0]["Name"]);
        Assert.AreEqual("customer-2", importService.BranchRows?[1]["CustomerId"]);
        Assert.IsNull(importService.CustomerRows);
    }

    [TestMethod]
    public async Task ImportFunctionRejectsUnsupportedFileTypesWithoutCallingService()
    {
        await using var stream = new MemoryStream(Encoding.UTF8.GetBytes("Name\r\nNorth\r\n"));
        var importService = new StubReferenceImportService();
        var customerImportArchive = new StubCustomerImportArchive();
        var function = new CustomersImportFunction(
            NullLogger<CustomersImportFunction>.Instance,
            importService,
            customerImportArchive);

        await Assert.ThrowsExactlyAsync<NotSupportedException>(
            () => function.Run(stream, "customers.json"));

        Assert.IsNull(importService.CustomerRows);
        Assert.IsNull(importService.BranchRows);
    }

    private sealed class StubReferenceImportService : IReferenceImportService
    {
        public IReadOnlyList<IReadOnlyDictionary<string, string>>? BranchRows { get; private set; }
        public IReadOnlyList<IReadOnlyDictionary<string, string>>? CustomerRows { get; private set; }

        public Task ImportBranchesAsync(
            IReadOnlyList<IReadOnlyDictionary<string, string>> rows,
            CancellationToken cancellationToken = default)
        {
            BranchRows = rows;
            return Task.CompletedTask;
        }

        public Task ImportCustomersAsync(
            IReadOnlyList<IReadOnlyDictionary<string, string>> rows,
            CancellationToken cancellationToken = default)
        {
            CustomerRows = rows;
            return Task.CompletedTask;
        }
    }

    private sealed class StubCustomerImportArchive : ICustomerImportArchive
    {
        public Task MoveToProcessedAsync(string name, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
    }
}

