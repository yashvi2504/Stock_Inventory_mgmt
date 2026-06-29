using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public int CompanyId { get; set; }

    public string? SupplierName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Gstnumber { get; set; }
    public decimal? OpeningBalance { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<PurchaseInvoice> PurchaseInvoices { get; set; } = new List<PurchaseInvoice>();
}
