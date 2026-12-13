using Microsoft.AspNetCore.Mvc;
using Sales.Contracts;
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
            try
            {
                var customers = await _referenceService.GetCustomersAsync();
                if (customers == null)
                    return NotFound("No customers found.");

                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving customers.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpGet]
        [Route("customer/{id}")]
        public async Task<ActionResult<CustomerReference>> Customer(Guid id)
        {
            try
            {
                var customer = await _referenceService.GetCustomerByIdAsync(id);
                if (customer == null)
                    return NotFound($"Customer with ID {id} not found.");
                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving customer.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    
        [HttpPost]
        [Route("customer")]
        public async Task<ActionResult<CustomerReference>> Customer([FromBody] string customerName)
        {
            try
            {
                if (customerName == null || string.IsNullOrWhiteSpace(customerName))
                {
                    _logger.LogWarning("Received null CustomerRequest.");
                    return BadRequest("Customer request cannot be null.");
                }

                var customer = await _referenceService.AddCustomer(customerName);

                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a customer.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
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

        [HttpGet]
        [Route("branch/{id}")]
        public async Task<ActionResult<BranchReference>> Branch(Guid id)
        {
            try
            {
                var branch = await _referenceService.GetBranchByIdAsync(id);
                if (branch == null)
                    return NotFound($"Branch with ID {id} not found.");
                return Ok(branch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving branch.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        [Route("branch")]
        public async Task<ActionResult<BranchReference>> Branch([FromBody] string branchName, Guid customerId)
        {
            try
            {
                if (branchName == null || string.IsNullOrWhiteSpace(branchName))
                {
                    _logger.LogWarning("Received null BranchRequest.");
                    return BadRequest("Branch request cannot be null.");
                }

                if (customerId == Guid.Empty)
                {
                    _logger.LogWarning("Received empty CustomerId for branch creation.");
                    return BadRequest("CustomerId cannot be empty.");
                }

                var customer = await _referenceService.GetCustomerByIdAsync(customerId);
                if (customer == null)
                {
                    _logger.LogWarning($"Customer with ID {customerId} not found.");
                    return NotFound($"Customer with ID {customerId} not found.");
                }

                var branch = await _referenceService.AddBranch(branchName, customerId);

                return Ok(branch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while adding a branch.");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while processing your request.");
            }
        }
    }
}
