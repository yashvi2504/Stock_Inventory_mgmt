using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class PurchaseInvoice
{
    public int PurchaseInvoiceId { get; set; }

    public int CompanyId { get; set; }

    public int SupplierId { get; set; }

    public string? InvoiceNumber { get; set; }

    public DateTime? PurchaseDate { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? Gstamount { get; set; }

    public decimal? TransportCost { get; set; }

    public decimal? GrandTotal { get; set; }
    public int? FinancialYearId { get; set; }
    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual Supplier Supplier { get; set; } = null!;
}
