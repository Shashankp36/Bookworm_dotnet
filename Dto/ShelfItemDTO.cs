using Bookworm.Model;
using System;

namespace Bookworm.Dto
{
    public class ShelfItemDTO
    {
        public int ShelfItemId { get; set; }
        public string AccessType { get; set; }
        public string ProductTitle { get; set; }
        public string UserName { get; set; }
        public string Format { get; set; }
        public DateTime? RentalStartDate { get; set; }
        public DateTime? RentalEndDate { get; set; }

        public string coverUrl { get; set; }

        public string productUrl { get; set; }

        public ShelfItemDTO() { }

        public ShelfItemDTO(ShelfItem item)
        {
            ShelfItemId = item.ShelfItemId;
            AccessType = item.AccessType.ToString();

            if (item.Purchase != null)
            {
                ProductTitle = item.Purchase.Product.Title;
                UserName = item.Purchase.User.UserName;
                Format = item.Purchase.Product.Format.FormatName;
                coverUrl = item.Purchase.Product.CoverUrl;
                productUrl = item.Purchase.Product.ProductUrl;
            }
            else if (item.Rental != null)
            {
                ProductTitle = item.Rental.Product.Title;
                UserName = item.Rental.User.UserName;
                RentalStartDate = item.Rental.RentalStart;
                RentalEndDate = item.Rental.RentalEnd;
                Format = item.Rental.Product.Format.FormatName;
                coverUrl = item.Rental.Product.CoverUrl;
                productUrl = item.Rental.Product.ProductUrl;
            }
        }
    }
}
