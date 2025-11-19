using Application.Commands.Orders;
using Application.Common;
using Application.DTOs;
using Application.Queries.Orders;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Order management operations including order lifecycle management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly ICommandHandler<CreateOrderCommand, Guid> _createOrderHandler;
        private readonly ICommandHandler<AddOrderItemCommand> _addItemHandler;
        private readonly ICommandHandler<UpdateOrderItemQuantityCommand> _updateQuantityHandler;
        private readonly ICommandHandler<RemoveOrderItemCommand> _removeItemHandler;
        private readonly ICommandHandler<ConfirmOrderCommand> _confirmOrderHandler;
        private readonly ICommandHandler<ShipOrderCommand> _shipOrderHandler;
        private readonly ICommandHandler<DeliverOrderCommand> _deliverOrderHandler;
        private readonly ICommandHandler<CancelOrderCommand> _cancelOrderHandler;
        private readonly IQueryHandler<GetOrderByIdQuery, OrderDto?> _getByIdHandler;
        private readonly IQueryHandler<GetOrderByOrderNumberQuery, OrderDto?> _getByOrderNumberHandler;
        private readonly IQueryHandler<GetOrdersByCustomerIdQuery, IEnumerable<OrderDto>> _getByCustomerHandler;
        private readonly IQueryHandler<GetAllOrdersQuery, IEnumerable<OrderDto>> _getAllHandler;
        
        public OrdersController(
            ICommandHandler<CreateOrderCommand, Guid> createOrderHandler,
            ICommandHandler<AddOrderItemCommand> addItemHandler,
            ICommandHandler<UpdateOrderItemQuantityCommand> updateQuantityHandler,
            ICommandHandler<RemoveOrderItemCommand> removeItemHandler,
            ICommandHandler<ConfirmOrderCommand> confirmOrderHandler,
            ICommandHandler<ShipOrderCommand> shipOrderHandler,
            ICommandHandler<DeliverOrderCommand> deliverOrderHandler,
            ICommandHandler<CancelOrderCommand> cancelOrderHandler,
            IQueryHandler<GetOrderByIdQuery, OrderDto?> getByIdHandler,
            IQueryHandler<GetOrderByOrderNumberQuery, OrderDto?> getByOrderNumberHandler,
            IQueryHandler<GetOrdersByCustomerIdQuery, IEnumerable<OrderDto>> getByCustomerHandler,
            IQueryHandler<GetAllOrdersQuery, IEnumerable<OrderDto>> getAllHandler)
        {
            _createOrderHandler = createOrderHandler;
            _addItemHandler = addItemHandler;
            _updateQuantityHandler = updateQuantityHandler;
            _removeItemHandler = removeItemHandler;
            _confirmOrderHandler = confirmOrderHandler;
            _shipOrderHandler = shipOrderHandler;
            _deliverOrderHandler = deliverOrderHandler;
            _cancelOrderHandler = cancelOrderHandler;
            _getByIdHandler = getByIdHandler;
            _getByOrderNumberHandler = getByOrderNumberHandler;
            _getByCustomerHandler = getByCustomerHandler;
            _getAllHandler = getAllHandler;
        }
        
        /// <summary>
        /// Get all orders
        /// </summary>
        /// <returns>List of all orders</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OrderDto>), 200)]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetAll()
        {
            var query = new GetAllOrdersQuery();
            var orders = await _getAllHandler.HandleAsync(query);
            return Ok(orders);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetById(Guid id)
        {
            var query = new GetOrderByIdQuery { OrderId = id };
            var order = await _getByIdHandler.HandleAsync(query);
            
            if (order == null)
                return NotFound();
                
            return Ok(order);
        }
        
        [HttpGet("by-order-number/{orderNumber}")]
        public async Task<ActionResult<OrderDto>> GetByOrderNumber(string orderNumber)
        {
            var query = new GetOrderByOrderNumberQuery { OrderNumber = orderNumber };
            var order = await _getByOrderNumberHandler.HandleAsync(query);
            
            if (order == null)
                return NotFound();
                
            return Ok(order);
        }
        
        [HttpGet("by-customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<OrderDto>>> GetByCustomer(Guid customerId)
        {
            var query = new GetOrdersByCustomerIdQuery { CustomerId = customerId };
            var orders = await _getByCustomerHandler.HandleAsync(query);
            return Ok(orders);
        }
        
        /// <summary>
        /// Create a new order
        /// </summary>
        /// <param name="command">Order creation details</param>
        /// <returns>ID of the created order</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Guid), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<Guid>> Create([FromBody] CreateOrderCommand command)
        {
            try
            {
                var orderId = await _createOrderHandler.HandleAsync(command);
                return CreatedAtAction(nameof(GetById), new { id = orderId }, orderId);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("{id}/items")]
        public async Task<ActionResult> AddItem(Guid id, [FromBody] AddOrderItemCommand command)
        {
            command.OrderId = id;
            
            try
            {
                await _addItemHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPut("{id}/items/{productId}/quantity")]
        public async Task<ActionResult> UpdateItemQuantity(Guid id, Guid productId, [FromBody] UpdateOrderItemQuantityCommand command)
        {
            command.OrderId = id;
            command.ProductId = productId;
            
            try
            {
                await _updateQuantityHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpDelete("{id}/items/{productId}")]
        public async Task<ActionResult> RemoveItem(Guid id, Guid productId)
        {
            var command = new RemoveOrderItemCommand { OrderId = id, ProductId = productId };
            
            try
            {
                await _removeItemHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("{id}/confirm")]
        public async Task<ActionResult> Confirm(Guid id)
        {
            var command = new ConfirmOrderCommand { OrderId = id };
            
            try
            {
                await _confirmOrderHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("{id}/ship")]
        public async Task<ActionResult> Ship(Guid id)
        {
            var command = new ShipOrderCommand { OrderId = id };
            
            try
            {
                await _shipOrderHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("{id}/deliver")]
        public async Task<ActionResult> Deliver(Guid id)
        {
            var command = new DeliverOrderCommand { OrderId = id };
            
            try
            {
                await _deliverOrderHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("{id}/cancel")]
        public async Task<ActionResult> Cancel(Guid id, [FromBody] CancelOrderCommand command)
        {
            command.OrderId = id;
            
            try
            {
                await _cancelOrderHandler.HandleAsync(command);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}