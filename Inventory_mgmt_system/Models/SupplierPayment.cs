using Inventory_mgmt_system.Models;

public partial class SupplierPayment
{
    public int SupplierPaymentId { get; set; }

    public int PurchaseInvoiceId { get; set; }

    public int? SupplierId { get; set; }

    public decimal? AmountPaid { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMode { get; set; }

    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual Supplier? Supplier { get; set; }
}