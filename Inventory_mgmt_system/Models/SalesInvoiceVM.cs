namespace Inventory_mgmt_system.Models
{
    public class SalesInvoiceVM
    {
        public int SalesInvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal? GrandTotal { get; set; }
        public string PaymentStatus { get; set; }

        public string CustomerName { get; set; }   // 🔥 IMPORTANT
    }
}
