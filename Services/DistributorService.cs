using GadgetHub.Api.DTOs;
using GadgetHub.Api.Interfaces;
using System.Text.Json;

namespace GadgetHub.Api.Services
{
    public class DistributorService : IDistributorService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DistributorService> _logger;
        private readonly Dictionary<string, string> _distributorUrls;
        
        public DistributorService(HttpClient httpClient, ILogger<DistributorService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            
            // Configure distributor API URLs - Updated to use HTTP
            _distributorUrls = new Dictionary<string, string>
            {
                { "TechWorld", "http://localhost:5001" },
                { "ElectroCom", "http://localhost:5002" },
                { "GadgetCentral", "http://localhost:5003" }
            };
        }
        
        public async Task<DistributorQuotationResponse?> RequestQuotationAsync(string distributorName, QuotationRequest request)
        {
            try
            {
                if (!_distributorUrls.TryGetValue(distributorName, out var baseUrl))
                {
                    _logger.LogWarning("Unknown distributor: {DistributorName}", distributorName);
                    return null;
                }
                
                var requestJson = JsonSerializer.Serialize(request);
                var content = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{baseUrl}/api/quotations", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var quotationResponse = JsonSerializer.Deserialize<DistributorQuotationResponse>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    
                    _logger.LogInformation("Received quotation from {DistributorName} for Order {OrderId}", 
                        distributorName, request.OrderId);
                    
                    return quotationResponse;
                }
                else
                {
                    _logger.LogWarning("Failed to get quotation from {DistributorName}. Status: {StatusCode}", 
                        distributorName, response.StatusCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting quotation from {DistributorName}", distributorName);
                return null;
            }
        }
        
        public async Task<bool> PlaceOrderAsync(string distributorName, int orderId, int quotationId)
        {
            try
            {
                if (!_distributorUrls.TryGetValue(distributorName, out var baseUrl))
                {
                    _logger.LogWarning("Unknown distributor: {DistributorName}", distributorName);
                    return false;
                }
                
                var orderRequest = new { OrderId = orderId, QuotationId = quotationId };
                var requestJson = JsonSerializer.Serialize(orderRequest);
                var content = new StringContent(requestJson, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{baseUrl}/api/orders", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Order {OrderId} placed successfully with {DistributorName}", 
                        orderId, distributorName);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Failed to place order {OrderId} with {DistributorName}. Status: {StatusCode}", 
                        orderId, distributorName, response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error placing order {OrderId} with {DistributorName}", orderId, distributorName);
                return false;
            }
        }
        
        public async Task<List<string>> GetAvailableDistributorsAsync()
        {
            return await Task.FromResult(_distributorUrls.Keys.ToList());
        }
    }
}
