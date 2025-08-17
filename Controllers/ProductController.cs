using Bookworm.Model;
using Bookworm.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/products")]
    [AllowAnonymous]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // Get all products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // Create a product (Admin only)
        [HttpPost]
      
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            var savedProduct = await _productService.SaveProductAsync(product);
            return CreatedAtAction(nameof(GetProductById), new { id = savedProduct.ProductId }, savedProduct);
        }

        // Get product by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            return Ok(product);
        }

        // Update product
        [HttpPut("{id}")]
    
        public async Task<ActionResult<Product>> UpdateProduct(int id, [FromBody] Product product)
        {
            var existing = await _productService.GetProductByIdAsync(id);
            if (existing == null)
                return NotFound();

            product.ProductId = id;
            var updated = await _productService.SaveProductAsync(product);
            return Ok(updated);
        }

        // Delete product
        [HttpDelete("{id}")]
    
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existing = await _productService.GetProductByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _productService.DeleteProductAsync(id);
            return NoContent();
        }

        // Filter endpoints
        [HttpGet("byGenre/all")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByGenre([FromQuery] string name)
        {
            return Ok(await _productService.FindByGenreNameAsync(name));
        }

        [HttpGet("byLanguage/all")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByLanguage([FromQuery] string name)
        {
            return Ok(await _productService.FindByLanguageNameAsync(name));
        }

        [HttpGet("byAuthor/all")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByAuthor([FromQuery] string name)
        {
            return Ok(await _productService.FindByAuthorNameAsync(name));
        }

        [HttpGet("byFormat/all")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByFormat([FromQuery] string name)
        {
            return Ok(await _productService.FindByFormatNameAsync(name));
        }

        [HttpGet("byPublisher/all")]
        public async Task<ActionResult<IEnumerable<Product>>> GetByPublisher([FromQuery] string name)
        {
            return Ok(await _productService.FindByPublisherNameAsync(name));
        }

        // Search
        // Search by title or author
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Product>>> SearchByTitleOrAuthor([FromQuery] string keyword)
        {
            var products = await _productService.SearchByTitleOrAuthorAsync(keyword);

            // Return empty list (200 OK) if no products found
            if (products == null || products.Count == 0)
                return Ok(new List<Product>());

            return Ok(products);
        }


        // Grouped results
        [HttpGet("grouped-by-genre")]
        public async Task<ActionResult<Dictionary<string, List<Product>>>> GetGroupedByGenre()
        {
            return Ok(await _productService.GroupByGenreAsync());
        }

        [HttpGet("grouped-by-language")]
        public async Task<ActionResult<Dictionary<string, List<Product>>>> GetGroupedByLanguage()
        {
            return Ok(await _productService.GroupByLanguageAsync());
        }

        [HttpGet("grouped-by-author")]
        public async Task<ActionResult<Dictionary<string, List<Product>>>> GetGroupedByAuthor()
        {
            return Ok(await _productService.GroupByAuthorAsync());
        }

        [HttpGet("grouped-by-format")]
        public async Task<ActionResult<Dictionary<string, List<Product>>>> GetGroupedByFormat()
        {
            return Ok(await _productService.GroupByFormatAsync());
        }

        [HttpGet("grouped-by-publisher")]
        public async Task<ActionResult<Dictionary<string, List<Product>>>> GetGroupedByPublisher()
        {
            return Ok(await _productService.GroupByPublisherAsync());
        }

        // Sorting
        [HttpGet("sort")]
        public async Task<ActionResult<IEnumerable<Product>>> SortProducts(
            [FromQuery] string sortBy = "title",
            [FromQuery] string sortDir = "asc")
        {
            var products = await _productService.GetAllProductsSortedAsync(sortBy, sortDir);
            if (products.Count == 0)
                return NoContent();

            return Ok(products);
        }

        // Filter by language and genre
        [HttpGet("filter")]
        public async Task<ActionResult<IEnumerable<Product>>> FilterByLanguageAndGenre(
            [FromQuery] string? language,
            [FromQuery] string? genre)
        {
            var products = await _productService.FilterByLanguageAndGenreAsync(language, genre);
            return Ok(products);
        }
    }
}
