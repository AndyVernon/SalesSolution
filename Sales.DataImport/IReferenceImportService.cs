namespace Sales.DataImport;

public interface IReferenceImportService
{
    Task ImportBranchesAsync(IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken cancellationToken = default);
    Task ImportCustomersAsync(IReadOnlyList<IReadOnlyDictionary<string, string>> rows, CancellationToken cancellationToken = default);
}
