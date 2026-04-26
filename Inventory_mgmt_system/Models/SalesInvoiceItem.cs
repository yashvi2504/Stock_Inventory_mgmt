using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class SalesInvoiceItem
{
    public int SalesInvoiceItemId { get; set; }

    public int SalesInvoiceId { get; set; }

    public int VariantId { get; set; }

    public int? BatchId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Gstpercent { get; set; }

    public decimal? Gstamount { get; set; }

    public decimal? LineTotal { get; set; }
    public virtual Batch? Batch { get; set; }

    public virtual SalesInvoice SalesInvoice { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;
}
