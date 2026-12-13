namespace Sales.Contracts
{
    public class BranchReference : GuidReferenceDTO
    {
        public Guid CustomerId { get; set; }

        public required virtual CustomerReference Customer { get; set; }
    }
}
