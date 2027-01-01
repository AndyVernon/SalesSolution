# Sales.DataImport

`Sales.DataImport` is an Azure Functions isolated-worker app that accepts customer and branch reference-data files from Azure Blob Storage. Each function reads one uploaded file, converts its data rows into dictionaries keyed by column header, and passes the rows to `IReferenceImportService` for the relevant entity type.

## Blob triggers

| Import | Blob container | Storage connection setting |
| --- | --- | --- |
| Branches | `import-branches` | `StorageConnection` |
| Customers | `import-customers` | `StorageConnection` |

The blob name is used to determine the file extension. Upload one file per blob; the file can contain any number of data rows.

## Supported file formats

- **CSV (`.csv`)**: The first row is the header row. Fields are parsed as CSV, including quoted fields and commas inside quoted values.
- **Excel (`.xlsx`)**: The first worksheet is read. Its first used row is treated as the header row.

Headers must be non-empty and unique (case-insensitive). Each data row is exposed to the import service as `IReadOnlyDictionary<string, string>`; values are strings, and dictionary header lookup is case-insensitive. Empty Excel rows are skipped. Unsupported extensions throw `NotSupportedException`; missing, blank, or duplicate headers throw `InvalidDataException`.

Example CSV shape:

```csv
Name,OldReference
North,customer-123
South,customer-456
```

The exact column names and values expected by the business import logic should be agreed with that logic; the file reader currently validates header shape, not entity-specific required columns or row values.

## Import service status

`BranchesImportFunction` and `CustomersImportFunction` call `IReferenceImportService.ImportBranchesAsync` and `ImportCustomersAsync` respectively after parsing succeeds. The current `ReferenceImportService` implementation only logs the number of received rows. It does **not** yet call an API, validate entity-specific data, or persist records to a database.

## Development and tests

Build the Function project from the repository root:

```powershell
dotnet build .\Sales.DataImport\Sales.DataImport.csproj
```

Run the import-function tests:

```powershell
dotnet test .\Tests\Sales.DataImport.Tests\Sales.DataImport.Tests.csproj
```

The tests cover CSV customer parsing, Excel branch parsing, routing rows to the relevant service method, and rejecting unsupported file extensions. They do not require a live Azure Storage account or API.
