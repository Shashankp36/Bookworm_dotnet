using Bookworm.Configuration;
using Bookworm.Dto;
using Bookworm.Model;
using Bookworm.Services;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Table = iText.Layout.Element.Table;

namespace Bookworm.Notify
{
    public class InvoiceGenerator
    {
        private const string COMPANY_NAME = "BookWorm Inc.";
        private const string COMPANY_ADDRESS = "5th Floor,SM VITA, India";
        private const string COMPANY_EMAIL = "bookworm12344321@gmail.com";
        private const string LOGO_PATH = "wwwroot/logo.png"; // adjust path for .NET

        private readonly SessionUserProvider _provider;

        public InvoiceGenerator(SessionUserProvider provider)
        {
            _provider = provider;
        }

        public async Task<byte[]> GenerateInvoicePdf(HttpContext context, int orderId, List<OrderItemHistoryDTO> items)

        {
            if (items == null || items.Count == 0)
                return null;

            using (var outputStream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(outputStream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf, PageSize.A4);

                // Add logo if exists
                if (File.Exists(LOGO_PATH))
                {
                    var logoImage = new iText.Layout.Element.Image(
                        iText.IO.Image.ImageDataFactory.Create(LOGO_PATH))
                        .SetHeight(50)
                        .SetAutoScale(true);
                    document.Add(logoImage);
                }

                // Company Info
                var companyInfo = new Paragraph(COMPANY_NAME)
                    .SetFontSize(18)
                    .SetMarginBottom(2);
                companyInfo.Add($"\n{COMPANY_ADDRESS}");
                companyInfo.Add($"\n{COMPANY_EMAIL}");
                document.Add(companyInfo);

                // Invoice title
                document.Add(new Paragraph("\nINVOICE")
                    .SetFontSize(20)
                    .SetTextAlignment(TextAlignment.CENTER));

                // Order Info
                document.Add(new Paragraph($"Order ID: {orderId}")
                    .SetFontSize(12)
                    .SetMarginTop(10));

                var currentUser = await _provider.GetCurrentUserAsync(context);
                if (currentUser != null)
                {
                    document.Add(new Paragraph($"Customer ID: {currentUser.UserId}")
                        .SetFontSize(12));
                }

                document.Add(new Paragraph($"Date: {items[0].PurchaseDate:yyyy-MM-dd}")
                    .SetFontSize(12));
                document.Add(new Paragraph("\n"));

                // Table setup
                Table table = new Table(new float[] { 2, 4, 2, 2, 3, 3 });
                table.SetWidth(UnitValue.CreatePercentValue(100));

                string[] headers = { "Product ID", "Title", "Type", "Price", "Purchase Date", "Rental Duration" };
                foreach (var header in headers)
                {
                    table.AddHeaderCell(new Cell()
                        .Add(new Paragraph(header))
                        .SetBackgroundColor(ColorConstants.LIGHT_GRAY)
                        .SetTextAlignment(TextAlignment.CENTER));
                }

                decimal total = 0;

                foreach (var item in items)
                {
                    table.AddCell(item.ProductId.ToString());
                    table.AddCell(item.Product?.Title ?? "-");
                    table.AddCell(item.ProductType ?? "-");
                    table.AddCell($"₹{item.PricePaid}");
                    table.AddCell(item.PurchaseDate?.ToString("yyyy-MM-dd") ?? "-");

                    string rentalPeriod = (item.RentalStart.HasValue && item.RentalEnd.HasValue)
                        ? $"{item.RentalStart:yyyy-MM-dd} to {item.RentalEnd:yyyy-MM-dd}"
                        : "-";
                    table.AddCell(rentalPeriod);

                    total += item.PricePaid;
                }

                // Total row
                Cell totalLabel = new Cell(1, 5)
                    .Add(new Paragraph("Total Amount"))
                    .SetTextAlignment(TextAlignment.RIGHT);
                table.AddCell(totalLabel);
                table.AddCell(new Paragraph($"₹{total}"));

                document.Add(table);

                // Footer
                var italicFont = PdfFontFactory.CreateFont(iText.IO.Font.Constants.StandardFonts.TIMES_ITALIC);
                document.Add(new Paragraph("\nThank you for your purchase!")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFont(italicFont)
                    .SetFontSize(12));

                document.Close();
                return outputStream.ToArray();
            }
        }
    }
}
