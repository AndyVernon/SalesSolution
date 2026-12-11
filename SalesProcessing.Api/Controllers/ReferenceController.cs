using Microsoft.AspNetCore.Mvc;
using SalesProcessing.Api.Interfaces;
using SalesProcessing.Api.Models;

namespace SalesProcessing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReferenceController : ControllerBase
    {
        private readonly IReferenceService _referenceService;
        private readonly ILogger<ReferenceController> _logger;

        public ReferenceController(IReferenceService referenceService, ILogger<ReferenceController> logger)
        {
            _referenceService = referenceService;
            _logger = logger;
        }

        [HttpGet]
        [Route("customers")]
        public async Task<ActionResult<DropDownResponse>> Customers()
        {
            var customers = await _referenceService.GetCustomersAsync();
            if (customers == null)
                return NotFound("No customers found.");

            return Ok(customers);
        }

        [HttpGet]
        [Route("branches")]
        public async Task<ActionResult<DropDownResponse>> Branches()
        {
            var branches = await _referenceService.GetBranchesAsync();
            if (branches == null)
                return NotFound("No branches found.");
            return Ok(branches);
        }
    }
}
