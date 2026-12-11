namespace SalesProcessing.Api.Services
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
            Sales.Contracts.DailySalesDTO dailySales,
            CancellationToken cancellationToken = default);

        Task<WeeklySales> UpsertWeeklySalesAsync(
            Sales.Contracts.DailySalesDTO dailySales,
            CancellationToken cancellationToken = default);
    }
}
