using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Sales.DataImport;

public class CustomersImportFunction
{
    private readonly ILogger<CustomersImportFunction> _logger;

    public CustomersImportFunction(ILogger<CustomersImportFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(CustomersImportFunction))]
    public async Task Run([BlobTrigger("import-customers/{name}", Connection = "StorageConnection")] Stream stream, string name)
    {
        using var blobStreamReader = new StreamReader(stream);
        var content = await blobStreamReader.ReadToEndAsync();
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, content);
    }
}