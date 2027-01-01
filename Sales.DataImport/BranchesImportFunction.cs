using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Sales.DataImport;

public class BranchesImportFunction
{
    private readonly ILogger<BranchesImportFunction> _logger;
    private readonly IReferenceImportService _importService;

    public BranchesImportFunction(ILogger<BranchesImportFunction> logger, IReferenceImportService importService)
    {
        _logger = logger;
        _importService = importService;
    }

    [Function(nameof(BranchesImportFunction))]
    public async Task Run([BlobTrigger("import-branches/{name}", Connection = "StorageConnection")] Stream stream, string name)
    {
        var rows = ReferenceImportFileReader.ReadRows(stream, name);
        await _importService.ImportBranchesAsync(rows);
        _logger.LogInformation("Processed {RowCount} rows from branch import file {Name}.", rows.Count, name);
    }
}