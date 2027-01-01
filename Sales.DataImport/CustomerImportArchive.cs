using Azure.Storage.Blobs;

namespace Sales.DataImport
{
    public interface ICustomerImportArchive
    {
        Task MoveToProcessedAsync(string name, CancellationToken cancellationToken = default);
    }

    public class CustomerImportArchive : ICustomerImportArchive
    {
        private readonly BlobContainerClient _container;

        public CustomerImportArchive(BlobServiceClient serviceClient)
        {
            _container = serviceClient.GetBlobContainerClient("import-customers");
        }

        public async Task MoveToProcessedAsync(string name, CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            var source = _container.GetBlobClient(name);
            var destiantion = _container.GetBlobClient($"processed/{name}");

            await using var content = await source.OpenReadAsync(cancellationToken: cancellationToken);

            await destiantion.UploadAsync(content, overwrite: true, cancellationToken: cancellationToken);

            await source.DeleteIfExistsAsync(cancellationToken: cancellationToken);
        }
    }
}
