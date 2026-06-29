namespace Inventory_mgmt_system.Models
{
    public class SalesInvoiceDto
    {
        public int CompanyId { get; set; }
        public int CustomerId { get; set; }
        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? Gstamount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TransportCharges { get; set; }
        public string? PaymentStatus { get; set; }
        public int SalesInvoiceId { get; set; }   // 🔥 REQUIRED
        public decimal? GrandTotal { get; set; }  // 🔥 REQUIRED
        // 🔥 ADD THIS
        public string CustomerName { get; set; }
    }
}
