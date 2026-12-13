using Microsoft.EntityFrameworkCore;
using Sales.Contracts;
using SalesProcessing.Api.Context;
using SalesProcessing.Api.Interfaces;
using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Services
{
    public class ReferenceService : IReferenceService
    {
        private readonly SalesDbContext _context;

        public ReferenceService(SalesDbContext context)
        {
            _context = context;
        }

        public async Task<BranchReference> AddBranch(string branchName, Guid customerId)
        {
            var current = await _context.Branches.FirstOrDefaultAsync(b => b.Name == branchName && b.CustomerId == customerId);
            if (current != null)
                throw new InvalidOperationException("Branch already exists.");

            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
                throw new InvalidOperationException("Customer not found.");

            var branch = new BranchReference
            {
                Id = Guid.NewGuid(),
                Name = branchName,
                CustomerId = customerId,
                Customer = customer
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

            return branch;
        }

        public async Task<CustomerReference> AddCustomer(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be null or whitespace.", nameof(customerName));

            var current = _context.Customers.FirstOrDefault(c => c.Name == customerName);
            if (current != null)
                throw new InvalidOperationException("Customer already exists.");

            var customer = new CustomerReference
            {
                Id = Guid.NewGuid(),
                Name = customerName
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<BranchReference?> GetBranchByIdAsync(Guid id)
        {
            return await _context.Branches.FindAsync(id);
        }

        public async Task<DropDownResponse> GetBranchesAsync(CancellationToken cancellationToken = default)
        {
            var branches = await _context.Branches.ToListAsync(cancellationToken);
            if (branches == null)
                throw new Exception("No branches found.");

            return new DropDownResponse
            {
                Items = branches.Select(branch => new DropDownResponseItem
                {
                    Key = branch.Id.ToString(),
                    Text = branch.Name
                }).ToList()
            };
        }

        public async Task<CustomerReference?> GetCustomerByIdAsync(Guid id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task<DropDownResponse> GetCustomersAsync(CancellationToken cancellationToken = default)
        {
            var customers = await _context.Customers.ToListAsync(cancellationToken);
            if (customers == null)
                throw new Exception("No customers found.");

            return new DropDownResponse
            {
                Items = customers.Select(customer => new DropDownResponseItem
                {
                    Key = customer.Id.ToString(),
                    Text = customer.Name
                }).ToList()
            };
        }
    }
}
