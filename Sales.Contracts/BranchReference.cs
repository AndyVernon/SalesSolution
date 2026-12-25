namespace Sales.Contracts
{
    public class BranchReference : GuidReferenceDTO
    {
        public string? OldReference { get; set; }
        public bool IsActive { get; set; }

        public Guid CustomerId { get; set; }

        public required virtual CustomerReference Customer { get; set; }
    }
}
