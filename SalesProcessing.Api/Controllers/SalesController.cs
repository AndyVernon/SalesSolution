using Microsoft.AspNetCore.Mvc;
using Sales.Contracts.DTO;
using SalesProcessing.Api.Interfaces;
using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;
        private readonly ILogger<SalesController> _logger;

        public SalesController(ISalesService salesService, ILogger<SalesController> logger)
        {
            _salesService = salesService;
            _logger = logger;
        }

        [HttpGet]
        [Route("dailysales")]
        public async Task<ActionResult<DailySalesResponse>> DailySales(
            [FromBody] DailySalesRequest request,
            CancellationToken cancellationToken)
        {
            var dailySales = await _salesService.GetDailySalesAsync(
                request.CustomerId,
                request.BranchId,
                request.StartDate,
                request.EndDate,
                cancellationToken);

            var response = new DailySalesResponse
            {
                CustomerId = request.CustomerId,
                BranchId = request.BranchId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                SalesRecords = dailySales.Select(sale => new DailySalesRecord
                {
                    Id = sale.Id,
                    SalesDate = sale.Date,
                    Amount = sale.Amount
                }).ToList()
            };
            return Ok(response);
        }

        [HttpPost]
        [Route("dailysales")]
        public async Task<IActionResult> DailySales(DailySalesDTO dailySales, CancellationToken cancellationToken)
        {
            try
            {
                await _salesService.AddDailySalesAsync(dailySales, cancellationToken);
                _logger.LogInformation("Daily sales record added successfully with Id: {Id}", dailySales.Id);
                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the daily sales record.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing the request.");
            }
        }

        [HttpPost]
        [Route("weeklysales")]
        public async Task<IActionResult> WeeklySales(DailySalesDTO dailySales, CancellationToken cancellationToken)
        {
            try
            {
                var weeklySalesEntity = await _salesService.UpsertWeeklySalesAsync(dailySales, cancellationToken);
                _logger.LogInformation("Weekly sales record added or updated successfully with Id: {Id}", weeklySalesEntity.Id);
                return StatusCode(StatusCodes.Status201Created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing the weekly sales record.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing the request.");
            }
        }
    }
}
