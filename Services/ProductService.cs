using Microsoft.EntityFrameworkCore;
using AutoMapper;
using GadgetHub.Api.Data;
using GadgetHub.Api.DTOs;
using GadgetHub.Api.Interfaces;
using GadgetHub.Api.Models;

namespace GadgetHub.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly GadgetHubDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;
        
        public ProductService(
            GadgetHubDbContext context,
            IMapper mapper,
            ILogger<ProductService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        
        public async Task<ProductsPagedResponse> GetProductsAsync(ProductSearchRequest request)
        {
            try
            {
                var query = _context.Products.Where(p => p.IsActive);
                
                // Apply search filter
                if (!string.IsNullOrEmpty(request.Search))
                {
                    var searchTerm = request.Search.ToLower();
                    query = query.Where(p => 
                        p.Name.ToLower().Contains(searchTerm) ||
                        p.Description.ToLower().Contains(searchTerm) ||
                        p.Brand.ToLower().Contains(searchTerm) ||
                        p.Category.ToLower().Contains(searchTerm));
                }
                
                // Apply category filter
                if (!string.IsNullOrEmpty(request.Category))
                {
                    query = query.Where(p => p.Category.ToLower() == request.Category.ToLower());
                }
                
                // Apply brand filter
                if (!string.IsNullOrEmpty(request.Brand))
                {
                    query = query.Where(p => p.Brand.ToLower() == request.Brand.ToLower());
                }
                
                // Apply price filters
                if (request.MinPrice.HasValue)
                {
                    query = query.Where(p => p.Price >= request.MinPrice.Value);
                }
                
                if (request.MaxPrice.HasValue)
                {
                    query = query.Where(p => p.Price <= request.MaxPrice.Value);
                }
                
                // Apply sorting
                query = request.SortBy?.ToLower() switch
                {
                    "price-asc" => query.OrderBy(p => p.Price),
                    "price-desc" => query.OrderByDescending(p => p.Price),
                    "name" => query.OrderBy(p => p.Name),
                    "rating" => query.OrderByDescending(p => p.Rating),
                    "newest" => query.OrderByDescending(p => p.CreatedAt),
                    _ => query.OrderByDescending(p => p.CreatedAt)
                };
                
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);
                
                var products = await query
                    .Skip((request.Page - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();
                
                var productResponses = _mapper.Map<List<ProductResponse>>(products);
                
                return new ProductsPagedResponse
                {
                    Products = productResponses,
                    TotalCount = totalCount,
                    Page = request.Page,
                    PageSize = request.PageSize,
                    TotalPages = totalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products with filters");
                throw;
            }
        }
        
        public async Task<ProductResponse?> GetProductByIdAsync(int productId)
        {
            try
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.ProductId == productId && p.IsActive);
                
                return product != null ? _mapper.Map<ProductResponse>(product) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {ProductId}", productId);
                throw;
            }
        }
        
        public async Task<List<ProductResponse>> GetProductsByCategoryAsync(string category)
        {
            try
            {
                var products = await _context.Products
                    .Where(p => p.Category.ToLower() == category.ToLower() && p.IsActive)
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();
                
                return _mapper.Map<List<ProductResponse>>(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products by category: {Category}", category);
                throw;
            }
        }
        
        public async Task<List<string>> GetCategoriesAsync()
        {
            try
            {
                return await _context.Products
                    .Where(p => p.IsActive)
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                throw;
            }
        }
        
        public async Task<List<string>> GetBrandsAsync()
        {
            try
            {
                return await _context.Products
                    .Where(p => p.IsActive)
                    .Select(p => p.Brand)
                    .Distinct()
                    .OrderBy(b => b)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting brands");
                throw;
            }
        }
    }
}
