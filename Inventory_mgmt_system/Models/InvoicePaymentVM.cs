namespace Inventory_mgmt_system.Models
{
    public class InvoicePaymentVM
    {
        public int PaymentId { get; set; }
        public int SalesInvoiceId { get; set; }

        // ✅ ADD THIS (THIS IS YOUR FIX)
        public string CustomerName { get; set; }

        // OPTIONAL (keep if needed)
        public string InvoiceNumber { get; set; }

        public DateTime? PaymentDate { get; set; }
        public string PaymentMode { get; set; }
        public decimal? AmountPaid { get; set; }
        public string ReferenceNumber { get; set; }
    }
}