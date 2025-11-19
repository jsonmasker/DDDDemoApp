using Application.Commands.Customers;
using Application.Common;
using Application.DTOs;
using Application.Queries.Customers;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Customer management operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class CustomersController : ControllerBase
    {
        private readonly ICommandHandler<CreateCustomerCommand, Guid> _createCustomerHandler;
        private readonly ICommandHandler<UpdateCustomerCommand> _updateCustomerHandler;
        private readonly ICommandHandler<UpdateCustomerAddressCommand> _updateAddressHandler;
        private readonly IQueryHandler<GetCustomerByIdQuery, CustomerDto?> _getByIdHandler;
        private readonly IQueryHandler<GetCustomerByEmailQuery, CustomerDto?> _getByEmailHandler;
        private readonly IQueryHandler<GetAllCustomersQuery, IEnumerable<CustomerDto>> _getAllHandler;
        
        public CustomersController(
            ICommandHandler<CreateCustomerCommand, Guid> createCustomerHandler,
            ICommandHandler<UpdateCustomerCommand> updateCustomerHandler,
            ICommandHandler<UpdateCustomerAddressCommand> updateAddressHandler,
            IQueryHandler<GetCustomerByIdQuery, CustomerDto?> getByIdHandler,
            IQueryHandler<GetCustomerByEmailQuery, CustomerDto?> getByEmailHandler,
            IQueryHandler<GetAllCustomersQuery, IEnumerable<CustomerDto>> getAllHandler)
        {
            _createCustomerHandler = createCustomerHandler;
            _updateCustomerHandler = updateCustomerHandler;
            _updateAddressHandler = updateAddressHandler;
            _getByIdHandler = getByIdHandler;
            _getByEmailHandler = getByEmailHandler;
            _getAllHandler = getAllHandler;
        }
        
        /// <summary>
        /// Get all customers
        /// </summary>
        /// <returns>List of all customers</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CustomerDto>), 200)]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var query = new GetAllCustomersQuery();
            var customers = await _getAllHandler.HandleAsync(query);
            return Ok(customers);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> GetById(Guid id)
        {
            var query = new GetCustomerByIdQuery { CustomerId = id };
            var customer = await _getByIdHandler.HandleAsync(query);
            
            if (customer == null)
                return NotFound();
                
            return Ok(customer);
        }
        
        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<CustomerDto>> GetByEmail(string email)
        {
            var query = new GetCustomerByEmailQuery { Email = email };
            var customer = await _getByEmailHandler.HandleAsync(query);
            
            if (customer == null)
                return NotFound();
                
            return Ok(customer);
        }
        
        /// <summary>
        /// Create a new customer
        /// </summary>
        /// <param name="command">Customer creation details</param>
        /// <returns>ID of the created customer</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateCustomerCommand command)
        {
            try
            {
                var customerId = await _createCustomerHandler.HandleAsync(command);
                return CreatedAtAction(nameof(GetById), new { id = customerId }, customerId);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCustomerCommand command)
        {
            command.CustomerId = id;
            
            try
            {
                await _updateCustomerHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }
        
        [HttpPut("{id}/address")]
        public async Task<ActionResult> UpdateAddress(Guid id, [FromBody] UpdateCustomerAddressCommand command)
        {
            command.CustomerId = id;
            
            try
            {
                await _updateAddressHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}