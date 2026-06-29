namespace Inventory_mgmt_system.Models
{
    public class SalesInvoiceCreateDto
    {
        public int CompanyId { get; set; }
        public int CustomerId { get; set; }
        public int FinancialYearId { get; set; }

        public DateTime? InvoiceDate { get; set; }

        public decimal? SubTotal { get; set; }
        public decimal? Gstamount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TransportCharges { get; set; }

        public string? PaymentStatus { get; set; }
    }
}
