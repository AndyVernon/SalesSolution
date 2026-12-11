using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Interfaces
{
    public interface IReferenceService
    {
        Task<DropDownResponse> GetBranchesAsync(CancellationToken cancellationToken = default);
        Task<DropDownResponse> GetCustomersAsync(CancellationToken cancellationToken = default);
    }
}
