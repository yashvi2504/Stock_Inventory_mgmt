using Inventory_mgmt_system.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ReportsController : Controller
{
    private readonly ElectronicsInventoryDbContext _context;

    public ReportsController(ElectronicsInventoryDbContext context)
    {
        _context = context;
    }

    public IActionResult VariantReport(int? variantId, string filter = "year")
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        if (companyId == null)
            return RedirectToAction("Login", "Account");

        DateTime fromDate = DateTime.MinValue;

        switch (filter)
        {
            case "15days":
                fromDate = DateTime.Now.AddDays(-15);
                break;

            case "month":
                fromDate = DateTime.Now.AddMonths(-1);
                break;

            case "year":
                fromDate = DateTime.Now.AddYears(-1);
                break;
        }

        var query = _context.SalesInvoiceItems
            .Include(x => x.SalesInvoice)
            .Include(x => x.Variant)
                .ThenInclude(v => v.Product)
            .Include(x => x.SalesInvoice.Customer)
            .Where(x => x.SalesInvoice.CompanyId == companyId);

        if (!string.IsNullOrEmpty(filter))
            query = query.Where(x => x.SalesInvoice.InvoiceDate >= fromDate);

        if (variantId.HasValue)
            query = query.Where(x => x.VariantId == variantId.Value);

        var report = query
            .GroupBy(x => new
            {
                x.VariantId,
                x.Variant.VariantName,
                x.Variant.Product.ProductName,
                x.SalesInvoice.Customer.CustomerName
            })
            .Select(g => new VariantReportDto
            {
                ProductName = g.Key.ProductName,
                VariantName = g.Key.VariantName,
                CustomerName = g.Key.CustomerName,

                TotalQty = g.Sum(x => x.Quantity ?? 0),

                TotalAmount = g.Sum(x => x.LineTotal ?? 0),

                AvgRate = g.Average(x => x.Rate ?? 0),

                LastPurchaseDate = g.Max(x => x.SalesInvoice.InvoiceDate),

                Profit =
                    g.Sum(x => x.LineTotal ?? 0)
                    -
                    g.Sum(x =>
                        (x.Quantity ?? 0)
                        *
                        (x.Variant.PurchasePrice ?? 0))
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToList();

        ViewBag.Count = report.Count;

        ViewBag.Variants = _context.ProductVariants
            .Where(x => x.CompanyId == companyId)
            .ToList();

        ViewBag.TopCustomer = report.FirstOrDefault();

        ViewBag.LeastCustomer = report.LastOrDefault();

        return View(report);
    }
    // ✅ PDF EXPORT
    public IActionResult ExportPdf(int? variantId, string filter)
    {
        int? companyId = HttpContext.Session.GetInt32("CompanyId");

        DateTime fromDate = DateTime.Now;

        if (filter == "15days")
            fromDate = DateTime.Now.AddDays(-15);
        else if (filter == "month")
            fromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
        else if (filter == "year")
            fromDate = new DateTime(DateTime.Now.Year, 1, 1);

        var query = _context.SalesInvoiceItems
            .Include(x => x.SalesInvoice)
            .Include(x => x.Variant)
                .ThenInclude(v => v.Product)
            .Include(x => x.SalesInvoice.Customer)
            .Where(x => x.SalesInvoice.CompanyId == companyId)
            .Where(x => x.SalesInvoice.InvoiceDate >= fromDate);

        if (variantId != null)
            query = query.Where(x => x.VariantId == variantId);

        var data = query.ToList();

        using (var stream = new MemoryStream())
        {
            var writer = new PdfWriter(stream);
            var pdf = new PdfDocument(writer);
            var document = new Document(pdf);
            var company = _context.Companies
    .FirstOrDefault(x => x.CompanyId == companyId);
            // ===============================
            // 🏢 COMPANY HEADER
            // ===============================
            document.Add(new Paragraph(company?.CompanyName ?? "Company Name")
       .SetFontSize(20));
            document.Add(new Paragraph("Variant Sales Report")
                .SetFontSize(16));

            document.Add(new Paragraph($"Date: {DateTime.Now:dd-MM-yyyy}"));
            document.Add(new Paragraph($"Filter: {filter ?? "All"}"));
            document.Add(new Paragraph(" "));

            // ===============================
            // 📊 SUMMARY
            // ===============================
            decimal totalSales = (decimal)data.Sum(x => x.LineTotal);
            decimal totalCost = (decimal)data.Sum(x => x.Quantity * x.Variant.PurchasePrice);
            decimal totalProfit = totalSales - totalCost;

            document.Add(new Paragraph($"Total Sales: ₹ {totalSales:N2}"));
            document.Add(new Paragraph($"Total Cost: ₹ {totalCost:N2}"));
            document.Add(new Paragraph($"Total Profit: ₹ {totalProfit:N2}"));
            document.Add(new Paragraph(" "));

            // ===============================
            // 📋 TABLE
            // ===============================
            Table table = new Table(8);
            table.SetWidth(UnitValue.CreatePercentValue(100));

            table.AddHeaderCell("Product");
            table.AddHeaderCell("Variant");
            table.AddHeaderCell("Customer");
            table.AddHeaderCell("Qty");
            table.AddHeaderCell("Purchase");
            table.AddHeaderCell("Total");
            table.AddHeaderCell("Profit");
            table.AddHeaderCell("Date");

            int totalQty = 0;

            foreach (var item in data)
            {
                decimal purchasePrice = (decimal)item.Variant.PurchasePrice;
                decimal cost = (decimal)(item.Quantity * purchasePrice);
                decimal profit = (decimal)(item.LineTotal - cost);

                totalQty += item.Quantity ?? 0;

                table.AddCell(item.Variant.Product.ProductName);
                table.AddCell(item.Variant.VariantName);
                table.AddCell(item.SalesInvoice.Customer.CustomerName);
                table.AddCell(item.Quantity.ToString());
                table.AddCell("₹ " + purchasePrice.ToString("N2"));
                table.AddCell("₹ " + ((item.LineTotal ?? 0)).ToString("N2"));
                table.AddCell("₹ " + profit.ToString("N2"));
                table.AddCell(item.SalesInvoice.InvoiceDate?.ToString("dd-MM-yyyy"));
            }

            // ===============================
            // 🔢 TOTAL ROW
            // ===============================
            table.AddCell("TOTAL");
            table.AddCell("");
            table.AddCell("");
            table.AddCell(totalQty.ToString());
            table.AddCell("");
            table.AddCell("₹ " + totalSales.ToString("N2"));
            table.AddCell("₹ " + totalProfit.ToString("N2"));
            table.AddCell("");

            document.Add(table);

            document.Close();
            return File(stream.ToArray(), "application/pdf", "VariantReport.pdf");
        }
    }
}