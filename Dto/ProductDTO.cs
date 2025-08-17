using Bookworm.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookworm.Dto
{
    public class ProductDTO
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public string Format { get; set; }
        public string CoverUrl { get; set; }
        public decimal Price { get; set; }

        public ProductDTO() { }

        public ProductDTO(Product product)
        {
            ProductId = product.ProductId;
            Title = product.Title;
            Format = product.Format.FormatName;
            CoverUrl = product.CoverUrl;
            Price = product.Price;
        }
    }
}
