namespace Sales.Contracts
{
    public class BaseReference
    {
        public required string Name { get; set; }
    }

    public class GuidReferenceDTO : BaseReference
    {
        public required Guid Id { get; set; }
    }
}
