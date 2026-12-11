namespace SalesProcessing.Api.Controllers
{
    public class DailySalesRecord
    {
        public Guid Id { get; set; }
        public DateTime SalesDate { get; set; }
        public decimal Amount { get; set; }
    }
}