using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class FinancialYear
{
    public int FinancialYearId { get; set; }

    public int CompanyId { get; set; }

    public string? YearName { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<InvoiceSetting> InvoiceSettings { get; set; } = new List<InvoiceSetting>();
}
