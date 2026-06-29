namespace Inventory_mgmt_system.Models
{
    public class SalesInvoiceItemDto
    {
        public int SalesInvoiceItemId { get; set; }
        public int SalesInvoiceId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Gstamount { get; set; }
        public decimal? LineTotal { get; set; }

        public string? InvoiceNumber { get; set; }
        public string? VariantName { get; set; }
        public string? BatchNumber { get; set; }
    }
}