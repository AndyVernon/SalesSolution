namespace Sales.Contracts
{
    public class CustomerReference : GuidReferenceDTO
    {
        public string? OldReference { get; set; }
        public bool IsActive { get; set; }
    }
}
