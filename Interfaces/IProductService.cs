using GadgetHub.Api.DTOs;

namespace GadgetHub.Api.Interfaces
{
    public interface IProductService
    {
        Task<ProductsPagedResponse> GetProductsAsync(ProductSearchRequest request);
        Task<ProductResponse?> GetProductByIdAsync(int productId);
        Task<List<ProductResponse>> GetProductsByCategoryAsync(string category);
        Task<List<string>> GetCategoriesAsync();
        Task<List<string>> GetBrandsAsync();
    }
}
