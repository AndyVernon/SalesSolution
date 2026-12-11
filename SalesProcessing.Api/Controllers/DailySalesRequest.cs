namespace SalesProcessing.Api.Controllers
{
    public class DailySalesRequest
    {
        public Guid CustomerId { get; internal set; }
        public Guid BranchId { get; internal set; }
        public DateTime StartDate { get; internal set; }
        public DateTime EndDate { get; internal set; }
    }
}