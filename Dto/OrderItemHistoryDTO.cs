using System;

namespace Bookworm.Dto
{
    public class OrderItemHistoryDTO
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductType { get; set; } // "ebook" or "audiobook"
        public decimal PricePaid { get; set; }
        public DateTime? PurchaseDate { get; set; } // nullable for rentals
        public DateTime? RentalStart { get; set; }  // nullable for purchases
        public DateTime? RentalEnd { get; set; }    // nullable for purchases
        public ProductDTO Product { get; set; }

        public OrderItemHistoryDTO() { }

        public OrderItemHistoryDTO(
            int orderId,
            int productId,
            string productType,
            decimal pricePaid,
            DateTime? purchaseDate,
            DateTime? rentalStart,
            DateTime? rentalEnd,
            ProductDTO product)
        {
            OrderId = orderId;
            ProductId = productId;
            ProductType = productType;
            PricePaid = pricePaid;
            PurchaseDate = purchaseDate;
            RentalStart = rentalStart;
            RentalEnd = rentalEnd;
            Product = product;
        }

        public override string ToString()
        {
            return $"OrderItemHistoryDTO [OrderId={OrderId}, ProductId={ProductId}, ProductType={ProductType}, " +
                   $"PricePaid={PricePaid}, PurchaseDate={PurchaseDate}, RentalStart={RentalStart}, RentalEnd={RentalEnd}, " +
                   $"Product={Product}]";
        }
    }
}
