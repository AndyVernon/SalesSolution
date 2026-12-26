using Sales.Contracts;

namespace Sales.Contracts.Tests;

[TestClass]
public class ReferenceContractTests
{
    [TestMethod]
    public void GuidReferenceDTOInheritsBaseReferenceName()
    {
        var reference = new GuidReferenceDTO
        {
            Id = Guid.NewGuid(),
            Name = "Customer 1"
        };

        Assert.AreEqual("Customer 1", reference.Name);
        Assert.AreEqual(reference.Id, ((GuidReferenceDTO)reference).Id);
    }

    [TestMethod]
    public void BranchReferenceRetainsCustomerRelationship()
    {
        var customer = new CustomerReference
        {
            Id = Guid.NewGuid(),
            Name = "Customer 1",
            IsActive = true
        };
        var branch = new BranchReference
        {
            Id = Guid.NewGuid(),
            Name = "Branch 1",
            CustomerId = customer.Id,
            Customer = customer
        };

        Assert.AreSame(customer, branch.Customer);
        Assert.AreEqual(customer.Id, branch.CustomerId);
    }

}
