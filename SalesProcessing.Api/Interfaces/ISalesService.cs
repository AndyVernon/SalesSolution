using Sales.Contracts;
using Sales.Contracts.DTO;

namespace SalesProcessing.Api.Interfaces
{
    public interface ISalesService
    {
        Task<List<DailySales>> GetDailySalesAsync(
            Guid customerId,
            Guid branchId,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default);

        Task AddDailySalesAsync(
            DailySalesDTO dailySales,
            CancellationToken cancellationToken = default);

        Task<WeeklySales> UpsertWeeklySalesAsync(
            DailySalesDTO dailySales,
            CancellationToken cancellationToken = default);
    }
}
