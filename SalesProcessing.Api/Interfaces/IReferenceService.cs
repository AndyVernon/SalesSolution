using Sales.Contracts;
using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Interfaces
{
    public interface IReferenceService
    {
        Task<BranchReference?> GetBranchByIdAsync(Guid id);
        Task<DropDownResponse> GetBranchesAsync(CancellationToken cancellationToken = default);
        
        Task<CustomerReference?> GetCustomerByIdAsync(Guid id);
        Task<DropDownResponse> GetCustomersAsync(CancellationToken cancellationToken = default);

        Task<CustomerReference> AddCustomer(string customerName);
        Task<BranchReference> AddBranch(string branchName, Guid customerId);

    }
}
