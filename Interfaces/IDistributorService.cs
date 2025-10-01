using GadgetHub.Api.DTOs;

namespace GadgetHub.Api.Interfaces
{
    public interface IDistributorService
    {
        Task<DistributorQuotationResponse?> RequestQuotationAsync(string distributorName, QuotationRequest request);
        Task<bool> PlaceOrderAsync(string distributorName, int orderId, int quotationId);
        Task<List<string>> GetAvailableDistributorsAsync();
    }
}
