using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Brand
{
    public int BrandId { get; set; }

    public int CompanyId { get; set; }

    public string? BrandName { get; set; }

    public string? ContactNumber { get; set; }

    public string? Email { get; set; }

    public string? Gstnumber { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
