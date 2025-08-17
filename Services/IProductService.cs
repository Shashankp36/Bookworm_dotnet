using System.Collections.Generic;
using System.Threading.Tasks;
using Bookworm.Model; // Replace with actual namespace for Product model
using System;

namespace Bookworm.Services
{
    public interface IProductService
    {
        Task<Product> SaveProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(int id);
        Task<List<Product>> GetAllProductsAsync();
        Task DeleteProductAsync(int id);

        Task<List<Product>> SearchByTitleAsync(string keyword);
        Task<List<Product>> FilterByPriceRangeAsync(decimal min, decimal max);
        Task<List<Product>> FindByAuthorIdAsync(int authorId);
        Task<List<Product>> FindByGenreIdAsync(int genreId);
        Task<List<Product>> FindByPublisherIdAsync(int publisherId);
        Task<List<Product>> SortByPriceAscAsync();
        Task<List<Product>> SortByPriceDescAsync();
        Task<List<Product>> FindAvailableProductsAsync();
        Task<List<Product>> FindByLanguageNameAsync(string languageName);
        Task<List<Product>> FindByFormatNameAsync(string formatName);
        Task<List<Product>> FindByGenreNameAsync(string genreName);
        Task<List<Product>> FindByAuthorNameAsync(string authorName);
        Task<List<Product>> FindByPublisherNameAsync(string publisherName);

        Task<Dictionary<string, List<Product>>> GroupByPublisherAsync();
        Task<Dictionary<string, List<Product>>> GroupByFormatAsync();
        Task<Dictionary<string, List<Product>>> GroupByLanguageAsync();
        Task<Dictionary<string, List<Product>>> GroupByGenreAsync();
        Task<Dictionary<string, List<Product>>> GroupByAuthorAsync();

        Task<List<Product>> SearchProductsAsync(
            string? title,
            string? author,
            string? language,
            string? genre,
            string? format,
            string? publisher
        );

        Task<List<Product>> GetAllProductsSortedAsync(string sortBy, string sortDir);
        Task<List<Product>> FilterByLanguageAndGenreAsync(string? language, string? genre);

        Task<List<Product>> SearchByTitleOrAuthorAsync(string keyword);
    }
}
