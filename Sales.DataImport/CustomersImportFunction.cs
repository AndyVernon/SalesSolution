using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Sales.DataImport;

public class CustomersImportFunction
{
    private readonly ILogger<CustomersImportFunction> _logger;
    private readonly IReferenceImportService _importService;
    private readonly ICustomerImportArchive _customerImportArchive;

    public CustomersImportFunction(ILogger<CustomersImportFunction> logger, IReferenceImportService importService, ICustomerImportArchive customerImportArchive)
    {
        _logger = logger;
        _importService = importService;
        _customerImportArchive = customerImportArchive;
    }

    [Function(nameof(CustomersImportFunction))]
    public async Task Run([BlobTrigger("import-customers/{name}", Connection = "StorageConnection")] Stream stream, string name)
    {
        var rows = ReferenceImportFileReader.ReadRows(stream, name);

        await _importService.ImportCustomersAsync(rows);

        await _customerImportArchive.MoveToProcessedAsync(name);

        _logger.LogInformation("Processed {RowCount} rows from customer import file {Name}.", rows.Count, name);
    }
}