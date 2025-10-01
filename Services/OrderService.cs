using AutoMapper;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Api.Data;
using GadgetHub.Api.DTOs;
using GadgetHub.Api.Interfaces;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Services
{
    public class OrderService : IOrderService
    {
        private readonly GadgetHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly IDistributorService _distributorService;
        private readonly IEmailService _emailService;
        private readonly ILogger<OrderService> _logger;
        
        public OrderService(
            GadgetHubDbContext context, 
            IMapper mapper, 
            IDistributorService distributorService,
            IEmailService emailService,
            ILogger<OrderService> logger)
        {
            _context = context;
            _mapper = mapper;
            _distributorService = distributorService;
            _emailService = emailService;
            _logger = logger;
        }
        
        public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
        {
            try
            {
                var order = _mapper.Map<Order>(request);
                
                // Calculate total amount
                order.TotalAmount = order.OrderItems.Sum(item => item.TotalPrice);
                order.OrderDate = DateTime.UtcNow;
                order.Status = OrderStatus.Pending;
                
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Order created successfully. OrderId: {OrderId}", order.OrderId);
                
                // Send order confirmation email
                try
                {
                    await _emailService.SendOrderConfirmationAsync(order);
                }
                catch (Exception emailEx)
                {
                    _logger.LogWarning(emailEx, "Failed to send order confirmation email for Order {OrderId}", order.OrderId);
                }
                
                return _mapper.Map<OrderResponse>(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order for customer {CustomerName}", request.CustomerName);
                throw;
            }
        }
        
        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.Quotations)
                        .ThenInclude(q => q.QuotationItems)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                return order != null ? _mapper.Map<OrderResponse>(order) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving order {OrderId}", orderId);
                throw;
            }
        }
        
        public async Task<List<OrderResponse>> GetAllOrdersAsync()
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.Quotations)
                        .ThenInclude(q => q.QuotationItems)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
                
                return _mapper.Map<List<OrderResponse>>(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all orders");
                throw;
            }
        }
        
        public async Task<OrderResponse?> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            try
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order == null) return null;
                
                var oldStatus = order.Status;
                order.Status = status;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Order {OrderId} status updated to {Status}", orderId, status);
                
                // Send email notification for completed orders
                if (status == OrderStatus.Completed && oldStatus != OrderStatus.Completed)
                {
                    try
                    {
                        await _emailService.SendOrderCompletedAsync(order);
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogWarning(emailEx, "Failed to send order completed email for Order {OrderId}", orderId);
                    }
                }
                
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating status for order {OrderId}", orderId);
                throw;
            }
        }
        
        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order == null) return false;
                
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Order {OrderId} deleted successfully", orderId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order {OrderId}", orderId);
                throw;
            }
        }
        
        public async Task<OrderResponse?> RequestQuotationsAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                if (order == null) return null;
                
                // Create quotation request
                var quotationRequest = new QuotationRequest
                {
                    OrderId = orderId,
                    CustomerEmail = order.CustomerEmail,
                    ShippingAddress = order.ShippingAddress,
                    Items = order.OrderItems.Select(oi => new QuotationItemRequest
                    {
                        ProductSku = oi.ProductSku,
                        ProductName = oi.ProductName,
                        Quantity = oi.Quantity
                    }).ToList()
                };
                
                // Request quotations from all distributors
                var distributors = await _distributorService.GetAvailableDistributorsAsync();
                var quotationTasks = distributors.Select(distributor => 
                    _distributorService.RequestQuotationAsync(distributor, quotationRequest)
                ).ToArray();
                
                var quotationResponses = await Task.WhenAll(quotationTasks);
                
                // Save received quotations to database
                foreach (var response in quotationResponses.Where(r => r != null))
                {
                    var quotation = _mapper.Map<Quotation>(response);
                    quotation.OrderId = orderId;
                    _context.Quotations.Add(quotation);
                }
                
                // Update order status
                order.Status = OrderStatus.QuotationRequested;
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Quotations requested for Order {OrderId} from {DistributorCount} distributors", 
                    orderId, quotationResponses.Count(r => r != null));
                
                // Send quotations received email
                try
                {
                    var quotations = quotationResponses.Where(r => r != null).Select(r => _mapper.Map<Quotation>(r)).ToList();
                    if (quotations.Any())
                    {
                        await _emailService.SendQuotationReceivedAsync(order, quotations);
                    }
                }
                catch (Exception emailEx)
                {
                    _logger.LogWarning(emailEx, "Failed to send quotations received email for Order {OrderId}", orderId);
                }
                
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotations for order {OrderId}", orderId);
                throw;
            }
        }
        
        public async Task<OrderResponse?> SelectBestQuotationAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Quotations)
                        .ThenInclude(q => q.QuotationItems)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                if (order == null || !order.Quotations.Any()) return null;
                
                // Select best quotation (lowest total price for now)
                var bestQuotation = order.Quotations
                    .Where(q => q.Status == QuotationStatus.Received)
                    .OrderBy(q => q.TotalPrice)
                    .ThenBy(q => q.EstimatedDeliveryDays)
                    .FirstOrDefault();
                
                if (bestQuotation != null)
                {
                    // Mark as selected
                    bestQuotation.IsSelected = true;
                    bestQuotation.Status = QuotationStatus.Selected;
                    
                    // Mark others as rejected
                    foreach (var quotation in order.Quotations.Where(q => q.QuotationId != bestQuotation.QuotationId))
                    {
                        quotation.Status = QuotationStatus.Rejected;
                    }
                    
                    // Update order
                    order.Status = OrderStatus.QuotationReceived;
                    order.SelectedDistributor = bestQuotation.DistributorName;
                    order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(bestQuotation.EstimatedDeliveryDays);
                    
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Best quotation selected for Order {OrderId}: {DistributorName} - ${TotalPrice}", 
                        orderId, bestQuotation.DistributorName, bestQuotation.TotalPrice);
                }
                
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error selecting best quotation for order {OrderId}", orderId);
                throw;
            }
        }
        
        public async Task<OrderResponse?> SelectOptimalDistributorCombinationAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .Include(o => o.Quotations)
                        .ThenInclude(q => q.QuotationItems)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                if (order == null || !order.Quotations.Any()) return null;
                
                var receivedQuotations = order.Quotations.Where(q => q.Status == QuotationStatus.Received).ToList();
                if (!receivedQuotations.Any()) return null;
                
                // Calculate single best distributor option (current method)
                var singleBestQuotation = receivedQuotations
                    .OrderBy(q => q.TotalPrice)
                    .ThenBy(q => q.EstimatedDeliveryDays)
                    .First();
                
                // Calculate optimal multi-distributor combination
                var combinationResult = CalculateOptimalDistributorCombination(order.OrderItems.ToList(), receivedQuotations);
                
                if (combinationResult.IsBetterThanSingleDistributor)
                {
                    var customerPaid = order.TotalAmount;
                    var distributorCost = combinationResult.TotalPrice;
                    var profit = customerPaid - distributorCost;
                    var profitMargin = (profit / customerPaid) * 100;
                    
                    _logger.LogInformation("Multi-distributor optimization for Order {OrderId}: Customer pays ${CustomerAmount}, Distributor cost ${DistributorCost}, Profit ${Profit} ({ProfitMargin:F1}%)", 
                        orderId, customerPaid, distributorCost, profit, profitMargin);
                    
                    // Mark selections for multi-distributor fulfillment
                    foreach (var selection in combinationResult.Selections)
                    {
                        var quotation = receivedQuotations.First(q => q.QuotationId == selection.QuotationId);
                        quotation.IsSelected = true;
                        quotation.Status = QuotationStatus.Selected;
                        
                        // Mark specific items for this distributor
                        foreach (var quotationItem in quotation.QuotationItems)
                        {
                            quotationItem.IsSelected = selection.Items.Any(oi => 
                                oi.ProductSku == quotationItem.ProductSku && oi.Quantity <= quotationItem.AvailableQuantity);
                        }
                    }
                    
                    // Mark others as rejected
                    foreach (var quotation in receivedQuotations.Where(q => !combinationResult.Selections.Any(s => s.QuotationId == q.QuotationId)))
                    {
                        quotation.Status = QuotationStatus.Rejected;
                    }
                    
                    // Update order with multi-distributor info
                    order.Status = OrderStatus.QuotationReceived;
                    order.SelectedDistributor = $"Multi-Distributor ({combinationResult.Selections.Count} suppliers)";
                    order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(combinationResult.MaxDeliveryDays);
                    // NOTE: Keep original order.TotalAmount - customer pays retail price, not distributor cost
                }
                else
                {
                    var customerPaid = order.TotalAmount;
                    var distributorCost = singleBestQuotation.TotalPrice;
                    var profit = customerPaid - distributorCost;
                    var profitMargin = (profit / customerPaid) * 100;
                    
                    _logger.LogInformation("Single distributor optimal for Order {OrderId}: {DistributorName}, Customer pays ${CustomerAmount}, Distributor cost ${DistributorCost}, Profit ${Profit} ({ProfitMargin:F1}%)", 
                        orderId, singleBestQuotation.DistributorName, customerPaid, distributorCost, profit, profitMargin);
                    
                    // Use single distributor approach
                    singleBestQuotation.IsSelected = true;
                    singleBestQuotation.Status = QuotationStatus.Selected;
                    
                    foreach (var quotation in receivedQuotations.Where(q => q.QuotationId != singleBestQuotation.QuotationId))
                    {
                        quotation.Status = QuotationStatus.Rejected;
                    }
                    
                    order.Status = OrderStatus.QuotationReceived;
                    order.SelectedDistributor = singleBestQuotation.DistributorName;
                    order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(singleBestQuotation.EstimatedDeliveryDays);
                }
                
                await _context.SaveChangesAsync();
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error selecting optimal distributor combination for order {OrderId}", orderId);
                throw;
            }
        }
        
        private DistributorCombinationResult CalculateOptimalDistributorCombination(List<OrderItem> orderItems, List<Quotation> quotations)
        {
            var result = new DistributorCombinationResult();
            
            _logger.LogInformation("Calculating optimal distributor combination for {ItemCount} items across {DistributorCount} distributors", 
                orderItems.Count, quotations.Count);
            
            // Calculate single best distributor total
            var singleBest = quotations.OrderBy(q => q.TotalPrice).First();
            var singleBestPrice = singleBest.TotalPrice;
            
            _logger.LogInformation("Single best distributor option: {DistributorName} - ${TotalPrice}", 
                singleBest.DistributorName, singleBestPrice);
            
            // For each order item, find the best distributor
            var selections = new List<OptimalDistributorSelection>();
            decimal totalOptimizedPrice = 0;
            int maxDeliveryDays = 0;
            
            foreach (var orderItem in orderItems)
            {
                _logger.LogInformation("Finding best distributor for item: {ProductName} (SKU: {ProductSku}, Qty: {Quantity})", 
                    orderItem.ProductName, orderItem.ProductSku, orderItem.Quantity);
                
                var bestQuotationForItem = quotations
                    .Where(q => q.QuotationItems.Any(qi => qi.ProductSku == orderItem.ProductSku && qi.AvailableQuantity >= orderItem.Quantity))
                    .Select(q => new
                    {
                        Quotation = q,
                        QuotationItem = q.QuotationItems.First(qi => qi.ProductSku == orderItem.ProductSku),
                        PricePerUnit = q.QuotationItems.First(qi => qi.ProductSku == orderItem.ProductSku).UnitPrice
                    })
                    .OrderBy(x => x.PricePerUnit)
                    .ThenBy(x => x.Quotation.EstimatedDeliveryDays)
                    .FirstOrDefault();
                
                if (bestQuotationForItem != null)
                {
                    var itemTotalPrice = bestQuotationForItem.PricePerUnit * orderItem.Quantity;
                    totalOptimizedPrice += itemTotalPrice;
                    maxDeliveryDays = Math.Max(maxDeliveryDays, bestQuotationForItem.Quotation.EstimatedDeliveryDays);
                    
                    _logger.LogInformation("Best option for {ProductSku}: {DistributorName} - ${UnitPrice} x {Quantity} = ${TotalPrice}", 
                        orderItem.ProductSku, bestQuotationForItem.Quotation.DistributorName, 
                        bestQuotationForItem.PricePerUnit, orderItem.Quantity, itemTotalPrice);
                    
                    // Group by distributor
                    var existingSelection = selections.FirstOrDefault(s => s.DistributorName == bestQuotationForItem.Quotation.DistributorName);
                    if (existingSelection != null)
                    {
                        existingSelection.Items.Add(orderItem);
                        existingSelection.TotalPrice += itemTotalPrice;
                        existingSelection.MaxDeliveryDays = Math.Max(existingSelection.MaxDeliveryDays, bestQuotationForItem.Quotation.EstimatedDeliveryDays);
                    }
                    else
                    {
                        selections.Add(new OptimalDistributorSelection
                        {
                            DistributorName = bestQuotationForItem.Quotation.DistributorName,
                            Items = new List<OrderItem> { orderItem },
                            TotalPrice = itemTotalPrice,
                            MaxDeliveryDays = bestQuotationForItem.Quotation.EstimatedDeliveryDays,
                            QuotationId = bestQuotationForItem.Quotation.QuotationId
                        });
                    }
                }
                else
                {
                    _logger.LogWarning("No suitable distributor found for item {ProductSku}", orderItem.ProductSku);
                }
            }
            
            result.Selections = selections;
            result.TotalPrice = totalOptimizedPrice;
            result.MaxDeliveryDays = maxDeliveryDays;
            result.SavingsAmount = singleBestPrice - totalOptimizedPrice;
            result.IsBetterThanSingleDistributor = totalOptimizedPrice < singleBestPrice && result.SavingsAmount > 5; // Minimum $5 savings to justify complexity
            
            _logger.LogInformation("Multi-distributor optimization result: Total ${OptimizedPrice} vs Single ${SinglePrice}, Savings: ${Savings}, Better: {IsBetter}", 
                totalOptimizedPrice, singleBestPrice, result.SavingsAmount, result.IsBetterThanSingleDistributor);
            
            if (result.IsBetterThanSingleDistributor)
            {
                _logger.LogInformation("Multi-distributor split: {DistributorCount} distributors selected", selections.Count);
                foreach (var selection in selections)
                {
                    _logger.LogInformation("  - {DistributorName}: {ItemCount} items, ${TotalPrice}", 
                        selection.DistributorName, selection.Items.Count, selection.TotalPrice);
                }
            }
            
            return result;
        }
        
        public async Task<OrderResponse?> PlaceMultiDistributorOrderAsync(int orderId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Quotations)
                        .ThenInclude(q => q.QuotationItems)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                if (order == null) return null;
                
                var selectedQuotations = order.Quotations.Where(q => q.IsSelected).ToList();
                if (!selectedQuotations.Any()) return null;
                
                var allOrdersSuccessful = true;
                var placedDistributors = new List<string>();
                
                // Place orders with each selected distributor
                foreach (var quotation in selectedQuotations)
                {
                    var success = await _distributorService.PlaceOrderAsync(
                        quotation.DistributorName, orderId, quotation.QuotationId);
                    
                    if (success)
                    {
                        quotation.Status = QuotationStatus.Selected;
                        placedDistributors.Add(quotation.DistributorName);
                        
                        _logger.LogInformation("Order {OrderId} placed successfully with {DistributorName} for selected items", 
                            orderId, quotation.DistributorName);
                    }
                    else
                    {
                        allOrdersSuccessful = false;
                        _logger.LogError("Failed to place order {OrderId} with {DistributorName}", 
                            orderId, quotation.DistributorName);
                    }
                }
                
                if (allOrdersSuccessful && placedDistributors.Any())
                {
                    order.Status = OrderStatus.OrderPlaced;
                    order.SelectedDistributor = string.Join(", ", placedDistributors);
                    
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Multi-distributor order {OrderId} placed successfully with {DistributorCount} distributors: {Distributors}", 
                        orderId, placedDistributors.Count, string.Join(", ", placedDistributors));
                    
                    // Send order placed email with multi-distributor info
                    try
                    {
                        var primaryQuotation = selectedQuotations.OrderBy(q => q.TotalPrice).First();
                        await _emailService.SendOrderPlacedAsync(order, primaryQuotation);
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogWarning(emailEx, "Failed to send order placed email for multi-distributor order {OrderId}", orderId);
                    }
                }
                else
                {
                    _logger.LogError("Failed to place multi-distributor order {OrderId}. Some distributors failed.", orderId);
                }
                
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing multi-distributor order {OrderId}", orderId);
                throw;
            }
        }

        public async Task<OrderResponse?> PlaceOrderWithDistributorAsync(int orderId, int quotationId)
        {
            try
            {
                var order = await _context.Orders
                    .Include(o => o.Quotations)
                    .FirstOrDefaultAsync(o => o.OrderId == orderId);
                
                if (order == null) return null;
                
                var quotation = order.Quotations.FirstOrDefault(q => q.QuotationId == quotationId);
                if (quotation == null) return null;
                
                // Place order with distributor
                var success = await _distributorService.PlaceOrderAsync(
                    quotation.DistributorName, orderId, quotationId);
                
                if (success)
                {
                    order.Status = OrderStatus.OrderPlaced;
                    order.SelectedDistributor = quotation.DistributorName;
                    quotation.IsSelected = true;
                    quotation.Status = QuotationStatus.Selected;
                    
                    await _context.SaveChangesAsync();
                    
                    _logger.LogInformation("Order {OrderId} placed successfully with {DistributorName}", 
                        orderId, quotation.DistributorName);
                    
                    // Send order placed email
                    try
                    {
                        await _emailService.SendOrderPlacedAsync(order, quotation);
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogWarning(emailEx, "Failed to send order placed email for Order {OrderId}", orderId);
                    }
                }
                
                return await GetOrderByIdAsync(orderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order {OrderId} with quotation {QuotationId}", orderId, quotationId);
                throw;
            }
        }
    }
    
    // Helper classes for multi-distributor optimization
    public class DistributorCombinationResult
    {
        public List<OptimalDistributorSelection> Selections { get; set; } = new List<OptimalDistributorSelection>();
        public decimal TotalPrice { get; set; }
        public int MaxDeliveryDays { get; set; }
        public decimal SavingsAmount { get; set; }
        public bool IsBetterThanSingleDistributor { get; set; }
    }
    
    public class OptimalDistributorSelection
    {
        public string DistributorName { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalPrice { get; set; }
        public int MaxDeliveryDays { get; set; }
        public int QuotationId { get; set; }
    }
}
