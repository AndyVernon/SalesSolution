namespace SalesProcessing.Api.Controllers
{
    public class DailySalesResponse
    {
        public Guid CustomerId { get; set; }
        public Guid BranchId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IEnumerable<DailySalesRecord> SalesRecords { get; set; } = [];
    }
}