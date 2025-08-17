using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Bookworm.Model;
using Bookworm.Data;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Services
{
    public class ProductService : IProductService
    {
        private readonly BookwormDbContext _context;

        public ProductService(BookwormDbContext context)
        {
            _context = context;
        }

        private IQueryable<Product> IncludeAllRelations()
        {
            return _context.Products
                .Include(p => p.Format)
                .Include(p => p.Language)
                .Include(p => p.Genre)
                .Include(p => p.Author)
                .Include(p => p.Publisher)
                .Include(p=>p.Discount);
        }

        public async Task<Product> SaveProductAsync(Product product)
        {
            if (product.Format != null && product.Format.FormatId != 0)
                product.Format = await _context.Formats.FindAsync(product.Format.FormatId)
                    ?? throw new ArgumentException("Invalid format ID");

            if (product.Language != null && product.Language.LanguageId != 0)
                product.Language = await _context.Languages.FindAsync(product.Language.LanguageId)
                    ?? throw new ArgumentException("Invalid language ID");

            if (product.Genre != null && product.Genre.GenreId != 0)
                product.Genre = await _context.Genres.FindAsync(product.Genre.GenreId)
                    ?? throw new ArgumentException("Invalid genre ID");

            if (product.Author != null && product.Author.AuthorId != 0)
                product.Author = await _context.Authors.FindAsync(product.Author.AuthorId)
                    ?? throw new ArgumentException("Invalid author ID");

            if (product.Publisher != null && product.Publisher.PublisherId != 0)
                product.Publisher = await _context.Publishers.FindAsync(product.Publisher.PublisherId)
                    ?? throw new ArgumentException("Invalid publisher ID");

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await IncludeAllRelations()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await IncludeAllRelations().ToListAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Product>> SearchByTitleAsync(string keyword)
        {
            return await IncludeAllRelations()
                .Where(p => p.Title.ToLower().Contains(keyword.ToLower()))
                .ToListAsync();
        }

        public async Task<List<Product>> FilterByPriceRangeAsync(decimal min, decimal max)
        {
            return await IncludeAllRelations()
                .Where(p => p.Price >= min && p.Price <= max)
                .ToListAsync();
        }

        public async Task<List<Product>> FindByAuthorIdAsync(int authorId)
        {
            return await IncludeAllRelations()
                .Where(p => p.Author != null && p.Author.AuthorId == authorId)
                .ToListAsync();
        }

        public async Task<List<Product>> FindByGenreIdAsync(int genreId)
        {
            return await IncludeAllRelations()
                .Where(p => p.Genre != null && p.Genre.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<List<Product>> FindByPublisherIdAsync(int publisherId)
        {
            return await IncludeAllRelations()
                .Where(p => p.Publisher != null && p.Publisher.PublisherId == publisherId)
                .ToListAsync();
        }

        public async Task<List<Product>> SortByPriceAscAsync()
        {
            return await IncludeAllRelations().OrderBy(p => p.Price).ToListAsync();
        }

        public async Task<List<Product>> SortByPriceDescAsync()
        {
            return await IncludeAllRelations().OrderByDescending(p => p.Price).ToListAsync();
        }

        public async Task<List<Product>> FindAvailableProductsAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Available == true)
                .ToListAsync();
        }

        public async Task<List<Product>> FindByLanguageNameAsync(string languageName)
        {
            return await IncludeAllRelations()
                .Where(p => p.Language != null && p.Language.LanguageName.ToLower() == languageName.ToLower())
                .ToListAsync();
        }

        public async Task<List<Product>> FindByFormatNameAsync(string formatName)
        {
            return await IncludeAllRelations()
                .Where(p => p.Format != null && p.Format.FormatName.ToLower() == formatName.ToLower())
                .ToListAsync();
        }

        public async Task<List<Product>> FindByGenreNameAsync(string genreName)
        {
            return await IncludeAllRelations()
                .Where(p => p.Genre != null && p.Genre.GenreName.ToLower() == genreName.ToLower())
                .ToListAsync();
        }

        public async Task<List<Product>> FindByAuthorNameAsync(string authorName)
        {
            return await IncludeAllRelations()
                .Where(p => p.Author != null && p.Author.AuthorName.ToLower() == authorName.ToLower())
                .ToListAsync();
        }

        public async Task<List<Product>> FindByPublisherNameAsync(string publisherName)
        {
            return await IncludeAllRelations()
                .Where(p => p.Publisher != null && p.Publisher.PublisherName.ToLower() == publisherName.ToLower())
                .ToListAsync();
        }

        public async Task<Dictionary<string, List<Product>>> GroupByGenreAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Genre != null)
                .GroupBy(p => p.Genre.GenreName)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());
        }

        public async Task<Dictionary<string, List<Product>>> GroupByLanguageAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Language != null)
                .GroupBy(p => p.Language.LanguageName)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());
        }

        public async Task<Dictionary<string, List<Product>>> GroupByAuthorAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Author != null)
                .GroupBy(p => p.Author.AuthorName)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());
        }

        public async Task<Dictionary<string, List<Product>>> GroupByFormatAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Format != null)
                .GroupBy(p => p.Format.FormatName)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());
        }

        public async Task<Dictionary<string, List<Product>>> GroupByPublisherAsync()
        {
            return await IncludeAllRelations()
                .Where(p => p.Publisher != null)
                .GroupBy(p => p.Publisher.PublisherName)
                .ToDictionaryAsync(g => g.Key, g => g.ToList());
        }

        public async Task<List<Product>> SearchProductsAsync(string title, string author, string language, string genre, string format, string publisher)
        {
            return await IncludeAllRelations()
                .Where(p => string.IsNullOrEmpty(title) || p.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                .Where(p => string.IsNullOrEmpty(author) || (p.Author != null && p.Author.AuthorName.Equals(author, StringComparison.OrdinalIgnoreCase)))
                .Where(p => string.IsNullOrEmpty(language) || (p.Language != null && p.Language.LanguageName.Equals(language, StringComparison.OrdinalIgnoreCase)))
                .Where(p => string.IsNullOrEmpty(genre) || (p.Genre != null && p.Genre.GenreName.Equals(genre, StringComparison.OrdinalIgnoreCase)))
                .Where(p => string.IsNullOrEmpty(format) || (p.Format != null && p.Format.FormatName.Equals(format, StringComparison.OrdinalIgnoreCase)))
                .Where(p => string.IsNullOrEmpty(publisher) || (p.Publisher != null && p.Publisher.PublisherName.Equals(publisher, StringComparison.OrdinalIgnoreCase)))
                .ToListAsync();
        }

        public async Task<List<Product>> GetAllProductsSortedAsync(string sortBy, string sortDir)
        {
            var query = IncludeAllRelations();

            if (sortDir.Equals("desc", StringComparison.OrdinalIgnoreCase))
                query = query.OrderByDescending(e => EF.Property<object>(e, sortBy));
            else
                query = query.OrderBy(e => EF.Property<object>(e, sortBy));

            return await query.ToListAsync();
        }

        public async Task<List<Product>> FilterByLanguageAndGenreAsync(string? languageName, string? genreName)
        { 
            var query = IncludeAllRelations();

            if (!string.IsNullOrWhiteSpace(languageName))
                query = query.Where(p => p.Language != null && p.Language.LanguageName.ToLower() == languageName.ToLower());

            if (!string.IsNullOrWhiteSpace(genreName))
                query = query.Where(p => p.Genre != null && p.Genre.GenreName.ToLower() == genreName.ToLower());

            return await query.ToListAsync();
        }
        public async Task<List<Product>> SearchByTitleOrAuthorAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Product>();
            }

            keyword = keyword.Trim().ToLower();

            return await IncludeAllRelations()
                .Where(p =>
                    p.Title.ToLower().Contains(keyword) ||
                    (p.Author != null && p.Author.AuthorName.ToLower().Contains(keyword))
                )
                .ToListAsync();
        }

    }
}
