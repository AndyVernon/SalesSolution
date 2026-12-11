using Microsoft.EntityFrameworkCore;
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
