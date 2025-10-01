using GadgetHub.Api.DTOs;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
        Task<OrderResponse?> GetOrderByIdAsync(int orderId);
        Task<List<OrderResponse>> GetAllOrdersAsync();
        Task<OrderResponse?> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<bool> DeleteOrderAsync(int orderId);
        
        // Quotation methods
        Task<OrderResponse?> RequestQuotationsAsync(int orderId);
        Task<OrderResponse?> SelectBestQuotationAsync(int orderId);
        Task<OrderResponse?> SelectOptimalDistributorCombinationAsync(int orderId);
        Task<OrderResponse?> PlaceOrderWithDistributorAsync(int orderId, int quotationId);
        Task<OrderResponse?> PlaceMultiDistributorOrderAsync(int orderId);
    }
}
