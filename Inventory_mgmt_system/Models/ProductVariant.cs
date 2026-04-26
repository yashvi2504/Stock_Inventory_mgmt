using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class ProductVariant
{
    public int VariantId { get; set; }

    public int CompanyId { get; set; }

    public int ProductId { get; set; }

    public string? VariantName { get; set; }

    public decimal? PurchasePrice { get; set; }

    public decimal? SellingPrice { get; set; }

    public decimal? Gst { get; set; }

    public virtual ICollection<Batch> Batches { get; set; } = new List<Batch>();

    public virtual Company Company { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new List<PurchaseInvoiceItem>();

    public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new List<SalesInvoiceItem>();

    public virtual ICollection<SerialNumber> SerialNumbers { get; set; } = new List<SerialNumber>();

    public virtual ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
