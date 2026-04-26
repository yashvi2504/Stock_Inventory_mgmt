using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Batch
{
    public int BatchId { get; set; }

    public int CompanyId { get; set; }

    public int VariantId { get; set; }

    public string? BatchNumber { get; set; }

    public int? PurchaseInvoiceId { get; set; }

    public DateOnly? MfgDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public int? QuantityPurchased { get; set; }

    public int? QuantityAvailable { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<SerialNumber> SerialNumbers { get; set; } = new List<SerialNumber>();
    public virtual PurchaseInvoice? PurchaseInvoice { get; set; }
    public virtual ProductVariant Variant { get; set; } = null!;
}
