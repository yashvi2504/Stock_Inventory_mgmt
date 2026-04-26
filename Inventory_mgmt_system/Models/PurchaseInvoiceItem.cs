using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class PurchaseInvoiceItem
{
    public int PurchaseInvoiceItemId { get; set; }

    public int PurchaseInvoiceId { get; set; }

    public int VariantId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Gstpercent { get; set; }

    public decimal? LineTotal { get; set; }

    public virtual PurchaseInvoice PurchaseInvoice { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;
}
