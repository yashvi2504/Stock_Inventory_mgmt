using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Unit
{
    public int UnitId { get; set; }

    public int CompanyId { get; set; }

    public string? UnitName { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
