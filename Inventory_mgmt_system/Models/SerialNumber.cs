using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class SerialNumber
{
    public int SerialId { get; set; }

    public int CompanyId { get; set; }

    public int VariantId { get; set; }

    public int BatchId { get; set; }

    public string? SerialNumber1 { get; set; }

    public string? Status { get; set; }

    public DateOnly? WarrantyStartDate { get; set; }

    public DateOnly? WarrantyEndDate { get; set; }

    public virtual Batch Batch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;
}
