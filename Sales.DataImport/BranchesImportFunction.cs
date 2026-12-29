using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Sales.DataImport;

public class BranchesImportFunction
{
    private readonly ILogger<BranchesImportFunction> _logger;

    public BranchesImportFunction(ILogger<BranchesImportFunction> logger)
    {
        _logger = logger;
    }

    [Function(nameof(BranchesImportFunction))]
    public async Task Run([BlobTrigger("branches/{name}", Connection = "")] Stream stream, string name)
    {
        using var blobStreamReader = new StreamReader(stream);
        var content = await blobStreamReader.ReadToEndAsync();
        _logger.LogInformation("C# Blob trigger function Processed blob\n Name: {name} \n Data: {content}", name, content);
    }
}