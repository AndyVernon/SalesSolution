using Microsoft.EntityFrameworkCore;
using SalesProcessing.Api.Context;
using System.Globalization;

namespace SalesProcessing.Api.Services
{
    public class SalesService : ISalesService
    {
        private readonly SalesDbContext _context;

        public SalesService(SalesDbContext context)
        {
            _context = context;
        }

        public Task<List<DailySales>> GetDailySalesAsync(
            Guid customerId,
            Guid branchId,
            DateTime startDate,
            DateTime endDate,
            CancellationToken cancellationToken = default)
        {
            return _context.DailySales
                .Where(sale => sale.CustomerId == customerId &&
                               sale.BranchId == branchId &&
                               sale.Date >= startDate &&
                               sale.Date <= endDate)
                .ToListAsync(cancellationToken);
        }

        public async Task AddDailySalesAsync(
            Sales.Contracts.DailySalesDTO dailySales,
            CancellationToken cancellationToken = default)
        {
            var dailySalesEntity = new DailySales
            {
                Id = dailySales.Id,
                CustomerId = dailySales.CustomerId,
                BranchId = dailySales.BranchId,
                Date = dailySales.SalesDate,
                Amount = dailySales.Amount,
                UploadedDate = dailySales.SubmissionDate
            };

            _context.DailySales.Add(dailySalesEntity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<WeeklySales> UpsertWeeklySalesAsync(
            Sales.Contracts.DailySalesDTO dailySales,
            CancellationToken cancellationToken = default)
        {
            var yearNumber = ISOWeek.GetYear(dailySales.SalesDate);
            var weekNumber = ISOWeek.GetWeekOfYear(dailySales.SalesDate);
            var weeklySalesEntity = await _context.WeeklySales.FirstOrDefaultAsync(sale =>
                sale.CustomerId == dailySales.CustomerId &&
                sale.BranchId == dailySales.BranchId &&
                sale.YearNumber == yearNumber &&
                sale.WeekNumber == weekNumber,
                cancellationToken);

            if (weeklySalesEntity is null)
            {
                weeklySalesEntity = new WeeklySales
                {
                    Id = dailySales.Id,
                    YearNumber = yearNumber,
                    WeekNumber = weekNumber,
                    CustomerId = dailySales.CustomerId,
                    BranchId = dailySales.BranchId,
                    Amount = dailySales.Amount
                };
                _context.WeeklySales.Add(weeklySalesEntity);
            }
            else
            {
                weeklySalesEntity.Amount += dailySales.Amount;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return weeklySalesEntity;
        }
    }
}
