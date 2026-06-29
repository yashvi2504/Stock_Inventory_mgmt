namespace Inventory_mgmt_system.Models
{
    public class SupplierPaymentDto
    {
        public int SupplierPaymentId { get; set; }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; }

        public decimal? AmountPaid { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string PaymentMode { get; set; }
    }
}