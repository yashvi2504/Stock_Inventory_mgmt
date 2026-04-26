using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class StockTransaction
{
    public int TransactionId { get; set; }

    public int CompanyId { get; set; }

    public int VariantId { get; set; }

    public int? BatchId { get; set; }

    public int? WarehouseId { get; set; }

    public string? TransactionType { get; set; }

    public int? ReferenceId { get; set; }

    public int? QuantityIn { get; set; }

    public int? QuantityOut { get; set; }

    public DateTime? TransactionDate { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ProductVariant Variant { get; set; } = null!;

    public virtual Warehouse? Warehouse { get; set; }
}
