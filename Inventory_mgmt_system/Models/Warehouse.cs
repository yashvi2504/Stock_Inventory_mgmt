using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Warehouse
{
    public int WarehouseId { get; set; }

    public int CompanyId { get; set; }

    public string? WarehouseName { get; set; }

    public string? Location { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();
}
