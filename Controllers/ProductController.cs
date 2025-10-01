using Microsoft.AspNetCore.Mvc;
using GadgetHub.Api.DTOs;
using GadgetHub.Api.Interfaces;

namespace GadgetHub.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;
        
        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }
        
        /// <summary>
        /// Get all products with filtering, sorting, and pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ProductsPagedResponse), 200)]
        public async Task<ActionResult<ProductsPagedResponse>> GetProducts(
            [FromQuery] string? search = null,
            [FromQuery] string? category = null,
            [FromQuery] string? brand = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null,
            [FromQuery] string? sortBy = "newest",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var request = new ProductSearchRequest
                {
                    Search = search,
                    Category = category,
                    Brand = brand,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    SortBy = sortBy,
                    Page = page,
                    PageSize = Math.Min(pageSize, 100) // Limit page size
                };
                
                var result = await _productService.GetProductsAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products");
                return StatusCode(500, new { message = "An error occurred while retrieving products" });
            }
        }
        
        /// <summary>
        /// Get product by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ProductResponse>> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    return NotFound(new { message = $"Product with ID {id} not found" });
                }
                
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the product" });
            }
        }
        
        /// <summary>
        /// Search products
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(ProductsPagedResponse), 200)]
        public async Task<ActionResult<ProductsPagedResponse>> SearchProducts(
            [FromQuery] string q,
            [FromQuery] string? category = null,
            [FromQuery] string? sortBy = "newest",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var request = new ProductSearchRequest
                {
                    Search = q,
                    Category = category,
                    SortBy = sortBy,
                    Page = page,
                    PageSize = Math.Min(pageSize, 100)
                };
                
                var result = await _productService.GetProductsAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products with query: {Query}", q);
                return StatusCode(500, new { message = "An error occurred while searching products" });
            }
        }
        
        /// <summary>
        /// Get available categories
        /// </summary>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(List<string>), 200)]
        public async Task<ActionResult<List<string>>> GetCategories()
        {
            try
            {
                var categories = await _productService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                return StatusCode(500, new { message = "An error occurred while retrieving categories" });
            }
        }
        
        /// <summary>
        /// Get available brands
        /// </summary>
        [HttpGet("brands")]
        [ProducesResponseType(typeof(List<string>), 200)]
        public async Task<ActionResult<List<string>>> GetBrands()
        {
            try
            {
                var brands = await _productService.GetBrandsAsync();
                return Ok(brands);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting brands");
                return StatusCode(500, new { message = "An error occurred while retrieving brands" });
            }
        }
    }
}
