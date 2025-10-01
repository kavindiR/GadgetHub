using Microsoft.AspNetCore.Mvc;
using GadgetHub.Api.DTOs;
using GadgetHub.Api.Interfaces;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrdersController> _logger;
        
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }
        
        /// <summary>
        /// Get all orders
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OrderResponse>), 200)]
        public async Task<ActionResult<IEnumerable<OrderResponse>>> GetAllOrders()
        {
            try
            {
                var orders = await _orderService.GetAllOrdersAsync();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                return StatusCode(500, "An error occurred while retrieving orders");
            }
        }
        
        /// <summary>
        /// Get order by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> GetOrder(int id)
        {
            try
            {
                var order = await _orderService.GetOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", id);
                return StatusCode(500, "An error occurred while retrieving the order");
            }
        }
        
        /// <summary>
        /// Create a new order and automatically process it through the complete SOC workflow
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(OrderResponse), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<OrderResponse>> CreateOrder([FromBody] CreateOrderRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                
                _logger.LogInformation("Creating new order for customer {CustomerName}", request.CustomerName);
                
                // Step 1: Create the order
                var order = await _orderService.CreateOrderAsync(request);
                
                _logger.LogInformation("Order {OrderId} created, starting SOC workflow...", order.OrderId);
                
                // Step 2: Automatically trigger the complete SOC workflow
                try
                {
                    // Request quotations from all distributors
                    _logger.LogInformation("Requesting quotations for order {OrderId}...", order.OrderId);
                    await _orderService.RequestQuotationsAsync(order.OrderId);
                    
                    // Wait a bit for quotations to be processed
                    await Task.Delay(2000);
                    
                    // Select best quotation automatically (with multi-distributor optimization)
                    _logger.LogInformation("Selecting optimal distributor combination for order {OrderId}...", order.OrderId);
                    var orderWithSelection = await _orderService.SelectOptimalDistributorCombinationAsync(order.OrderId);
                    
                    if (orderWithSelection != null)
                    {
                        var selectedQuotations = orderWithSelection.Quotations?.Where(q => q.IsSelected).ToList();
                        if (selectedQuotations != null && selectedQuotations.Any())
                        {
                            OrderResponse? finalOrder = null;
                            
                            if (selectedQuotations.Count > 1)
                            {
                                // Multi-distributor order
                                _logger.LogInformation("Multi-distributor optimization selected for order {OrderId}: {DistributorCount} distributors", 
                                    order.OrderId, selectedQuotations.Count);
                                
                                var distributorNames = string.Join(", ", selectedQuotations.Select(q => q.DistributorName));
                                _logger.LogInformation("Selected distributors for order {OrderId}: {Distributors}", 
                                    order.OrderId, distributorNames);
                                
                                finalOrder = await _orderService.PlaceMultiDistributorOrderAsync(order.OrderId);
                            }
                            else
                            {
                                // Single distributor order
                                var selectedQuotation = selectedQuotations.First();
                                _logger.LogInformation("Single distributor selected for order {OrderId}: {DistributorName} - ${TotalPrice}", 
                                    order.OrderId, selectedQuotation.DistributorName, selectedQuotation.TotalPrice);
                                
                                finalOrder = await _orderService.PlaceOrderWithDistributorAsync(order.OrderId, selectedQuotation.QuotationId);
                            }
                            
                            if (finalOrder != null)
                            {
                                _logger.LogInformation("Order {OrderId} workflow completed successfully", order.OrderId);
                                return CreatedAtAction(nameof(GetOrder), new { id = finalOrder.OrderId }, finalOrder);
                            }
                        }
                    }
                    
                    // If automatic workflow fails, return the created order anyway
                    _logger.LogWarning("Automatic workflow failed for order {OrderId}, returning created order", order.OrderId);
                    return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
                }
                catch (Exception workflowEx)
                {
                    _logger.LogError(workflowEx, "Error in automatic workflow for order {OrderId}", order.OrderId);
                    // Return the created order even if workflow fails
                    return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for customer {CustomerName}", request.CustomerName);
                return StatusCode(500, "An error occurred while creating the order");
            }
        }
        
        /// <summary>
        /// Update order status
        /// </summary>
        [HttpPut("{id}/status")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> UpdateOrderStatus(int id, [FromBody] OrderStatus status)
        {
            try
            {
                var order = await _orderService.UpdateOrderStatusAsync(id, status);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for order {OrderId}", id);
                return StatusCode(500, "An error occurred while updating the order status");
            }
        }
        
        /// <summary>
        /// Delete an order
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            try
            {
                var success = await _orderService.DeleteOrderAsync(id);
                if (!success)
                {
                    return NotFound($"Order with ID {id} not found");
                }
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", id);
                return StatusCode(500, "An error occurred while deleting the order");
            }
        }
        
        /// <summary>
        /// Request quotations for order from all distributors
        /// </summary>
        [HttpPost("{id}/request-quotations")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> RequestQuotations(int id)
        {
            try
            {
                var order = await _orderService.RequestQuotationsAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotations for order {OrderId}", id);
                return StatusCode(500, "An error occurred while requesting quotations");
            }
        }
        
        /// <summary>
        /// Select optimal distributor combination (may split order across multiple distributors for better pricing)
        /// </summary>
        [HttpPost("{id}/select-optimal-combination")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> SelectOptimalDistributorCombination(int id)
        {
            try
            {
                var order = await _orderService.SelectOptimalDistributorCombinationAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found or no quotations available");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error selecting optimal distributor combination for order {OrderId}", id);
                return StatusCode(500, "An error occurred while optimizing distributor selection");
            }
        }
        
        /// <summary>
        /// Select best quotation automatically (single distributor - legacy method)
        /// </summary>
        [HttpPost("{id}/select-best-quotation")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> SelectBestQuotation(int id)
        {
            try
            {
                var order = await _orderService.SelectBestQuotationAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found or no quotations available");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error selecting best quotation for order {OrderId}", id);
                return StatusCode(500, "An error occurred while selecting the best quotation");
            }
        }
        
        /// <summary>
        /// Place order with selected distributor
        /// </summary>
        [HttpPost("{id}/place-order/{quotationId}")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<OrderResponse>> PlaceOrderWithDistributor(int id, int quotationId)
        {
            try
            {
                var order = await _orderService.PlaceOrderWithDistributorAsync(id, quotationId);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} or quotation with ID {quotationId} not found");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order {OrderId} with quotation {QuotationId}", id, quotationId);
                return StatusCode(500, "An error occurred while placing the order");
            }
        }
        
        /// <summary>
        /// Place order with multiple distributors (for multi-distributor optimization)
        /// </summary>
        [HttpPost("{id}/place-multi-distributor")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> PlaceMultiDistributorOrder(int id)
        {
            try
            {
                var order = await _orderService.PlaceMultiDistributorOrderAsync(id);
                if (order == null)
                {
                    return NotFound($"Order with ID {id} not found or no distributors selected");
                }
                
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing multi-distributor order {OrderId}", id);
                return StatusCode(500, "An error occurred while placing the multi-distributor order");
            }
        }
        
        /// <summary>
        /// Complete full order workflow: Request quotations -> Select best -> Place order
        /// </summary>
        [HttpPost("{id}/complete-workflow")]
        [ProducesResponseType(typeof(OrderResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<OrderResponse>> CompleteOrderWorkflow(int id)
        {
            try
            {
                // Step 1: Request quotations
                var orderWithQuotations = await _orderService.RequestQuotationsAsync(id);
                if (orderWithQuotations == null)
                {
                    return NotFound($"Order with ID {id} not found");
                }
                
                // Wait a bit for quotations to be processed
                await Task.Delay(1000);
                
                // Step 2: Select best quotation
                var orderWithSelection = await _orderService.SelectBestQuotationAsync(id);
                if (orderWithSelection == null)
                {
                    return BadRequest("No quotations available for selection");
                }
                
                // Step 3: Place order with selected distributor
                var selectedQuotation = orderWithSelection.Quotations.FirstOrDefault(q => q.IsSelected);
                if (selectedQuotation != null)
                {
                    var finalOrder = await _orderService.PlaceOrderWithDistributorAsync(id, selectedQuotation.QuotationId);
                    return Ok(finalOrder);
                }
                
                return BadRequest("Failed to complete order workflow");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing workflow for order {OrderId}", id);
                return StatusCode(500, "An error occurred while completing the order workflow");
            }
        }
    }
}
