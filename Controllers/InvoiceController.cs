using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Bookworm.Dto;
using Bookworm.Services;
using Bookworm.Notify; // Assuming you have InvoiceGenerator here
using Bookworm.Configuration; // For SessionUserProvider

namespace Bookworm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly SessionUserProvider _sessionUserProvider;
        private readonly IOrderHistoryService _orderHistoryService;
        private readonly InvoiceGenerator _invoiceGenerator;

        public InvoiceController(
            SessionUserProvider sessionUserProvider,
            IOrderHistoryService orderHistoryService,
            InvoiceGenerator invoiceGenerator)
        {
            _sessionUserProvider = sessionUserProvider;
            _orderHistoryService = orderHistoryService;
            _invoiceGenerator = invoiceGenerator;
        }

        [HttpGet("download/{orderId}")]
        public async Task<IActionResult> DownloadInvoice(int orderId)
        {
            Console.WriteLine(orderId);

            // Properly await and assign
            var currentUser = await _sessionUserProvider.GetCurrentUserAsync(HttpContext);
            if (currentUser == null)
                return Unauthorized();

            int userId = currentUser.UserId;

            // Await order history
            var allHistory = await _orderHistoryService.GetOrderHistoryByUserIdAsync(userId);
            Console.WriteLine(allHistory);

            // Filter for the specific order
            var filtered = allHistory.Where(o => o.OrderId == orderId).ToList();
            Console.WriteLine(filtered);

            if (!filtered.Any())
                return NotFound();

            // If InvoiceGenerator.GenerateInvoicePdf is async (as in your previous code), await it:
            // Pass HttpContext if your invoice generator needs it (e.g., for user info):
            var pdfContent = await _invoiceGenerator.GenerateInvoicePdf(HttpContext, orderId, filtered);

            if (pdfContent == null)
                return StatusCode(StatusCodes.Status500InternalServerError, "Failed to generate invoice.");

            return File(pdfContent, "application/pdf", $"Invoice_Order_{orderId}.pdf");
        }
    }
}
