using Bookworm.Configuration;
using Bookworm.Dto;
using Bookworm.Model;
using Bookworm.Services;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly IOrderService _orderService;
        private readonly IOrderDetailService _orderDetailService;
        private readonly IPurchaseService _purchaseService;
        private readonly IRentalService _rentalService;
        private readonly ICartService _cartService;
        private readonly SessionUserProvider _provider;
        private readonly IRoyaltyPaymentService _royaltyService;
        private readonly EmailServiceClient _emailClient;


        public OrderController(
            ITransactionService transactionService,
            IOrderService orderService,
            IOrderDetailService orderDetailService,
            IPurchaseService purchaseService,
            IRentalService rentalService,
            ICartService cartService,
            SessionUserProvider provider,
            IRoyaltyPaymentService royaltyService,
            EmailServiceClient emailClient
             
            )
        {
            _transactionService = transactionService;
            _orderService = orderService;
            _orderDetailService = orderDetailService;
            _purchaseService = purchaseService;
            _rentalService = rentalService;
            _cartService = cartService;
            _provider = provider;
            _royaltyService = royaltyService;
            _emailClient = emailClient;

        }

        [HttpPost("pay")]
        public async Task<IActionResult> PlaceOrder([FromQuery] decimal amount, [FromQuery] string paymentMode)
        {
            var user = await _provider.GetCurrentUserAsync(HttpContext);
            if (user == null)
                return Unauthorized("User not logged in.");

            int userId = user.UserId;

            var order = await _orderService.CreateOrderAsync(userId, amount);
            var txn = await _transactionService.CreateTransactionAsync(userId, order, amount, paymentMode, true);

            var cart = await _cartService.GetCartEntityByUserIdAsync(userId);
            var items = await _cartService.GetCartItemsWithProductsAsync(userId);

            await _orderDetailService.SaveOrderDetailsAsync(order, items);

            foreach (var item in items)
            {
                if (item.ItemType == ItemType.PURCHASE)
                {
                    var purchase = await _purchaseService.SaveAsync(order, item);
                    await _royaltyService.SaveRoyaltyAsync(purchase, item, order);
                }
                else
                {
                    var rental = await _rentalService.SaveAsync(order, item);
                    await _royaltyService.SaveRoyaltyAsync(rental, item, order);
                }
            }

            await _cartService.ClearCartAsync(cart);

            await SendInvoiceEmailAsync(user, order, items.ToList(), amount, _emailClient);

            return Ok($"✅ Order placed successfully. Transaction ID: {txn.TransactionId}");
        }

        private async Task SendInvoiceEmailAsync(User user, Order order, List<CartItem> items, decimal amount, EmailServiceClient emailClient)
        {
            var itemRows = new StringBuilder();

            foreach (var item in items)
            {
                string bookTitle = item.Product.Title;
                string format = item.ItemType.ToString();
                decimal? price = item.Product.DiscountedPrice;
                if (format.Equals("RENTAL"))
                {
                    price =item.Product.RentPerDay*item.Days;
                }
               

                itemRows.Append("<tr>")
                        .Append($"<td>{bookTitle}</td>")
                        .Append($"<td>{format}</td>")
                        .Append($"<td>₹{price}</td>")
                        .Append("</tr>");
            }

            string invoiceHtml = $@"
    <!DOCTYPE html><html><head><meta charset='UTF-8'>
    <style>
        body {{ font-family: Arial, sans-serif; }}
        .invoice-box {{ max-width: 800px; margin: auto; padding: 30px; border: 1px solid #eee; box-shadow: 0 0 10px rgba(0,0,0,0.15); }}
        table {{ width: 100%; border-collapse: collapse; }}
        th, td {{ padding: 10px; text-align: left; border: 1px solid #ddd; }}
        th {{ background-color: #f2f2f2; }}
        .total {{ font-weight: bold; }}
    </style>
    </head><body><div class='invoice-box'>
    <h2>Bookworm - Invoice</h2>
    <p><strong>Invoice ID:</strong> {order.OrderId}<br/>
    <strong>Date:</strong> {order.OrderDate:yyyy-MM-dd}<br/>
    <strong>Customer Name:</strong> {user.UserName}<br/>
    <strong>Email:</strong> {user.UserEmail}</p>
    <table>
    <thead><tr><th>Book Title</th><th>Format</th><th>Price</th></tr></thead><tbody>
    {itemRows}
    <tr class='total'><td colspan='2' style='text-align:right;'>Grand Total:</td><td>₹{amount}</td></tr>
    </tbody></table>
    <p style='margin-top:30px;'>Thank you for shopping with Bookworm!</p>
    </div></body></html>
    ";

            var mailRequest = new MailRequest 
            {
                To = user.UserEmail,
                Subject = $"Thank You for Your Purchase – Invoice #{order.OrderId}",
                Message = invoiceHtml
            };

            try
            {
               await emailClient.SendEmailAsync(mailRequest);
                //Console.WriteLine("✅ Email sent: " + response);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("❌ Email failed: " + ex.Message);
            }
        }

    }
}
