using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int CompanyId { get; set; }

    public string? ProductName { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public int? UnitId { get; set; }

    public bool HasSerialNumber { get; set; }

    public string? Description { get; set; }

    public virtual Brand? Brand { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();

    public virtual Unit? Unit { get; set; }
}
