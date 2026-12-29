using Microsoft.Extensions.Logging;

namespace Sales.DataImport;

public sealed class ReferenceImportService : IReferenceImportService
{
    private readonly ILogger<ReferenceImportService> _logger;

    public ReferenceImportService(ILogger<ReferenceImportService> logger)
    {
        _logger = logger;
    }

    public Task ImportBranchesAsync(IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rows);
        cancellationToken.ThrowIfCancellationRequested();
        _logger.LogInformation("Received {RowCount} branch rows for import.", rows.Count);
        return Task.CompletedTask;
    }

    public Task ImportCustomersAsync(IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rows);
        cancellationToken.ThrowIfCancellationRequested();
        _logger.LogInformation("Received {RowCount} customer rows for import.", rows.Count);
        return Task.CompletedTask;
    }
}
