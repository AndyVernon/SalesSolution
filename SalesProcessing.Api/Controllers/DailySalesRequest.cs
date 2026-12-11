using System.ComponentModel.DataAnnotations;

namespace SalesProcessing.Api.Controllers
{
    public class DailySalesRequest
    {
        [Required]
        public Guid CustomerId { get; set; }
        [Required]
        public Guid BranchId { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
    }
}