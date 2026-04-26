using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class InvoiceSetting
{
    public int InvoiceSettingId { get; set; }

    public int CompanyId { get; set; }

    public int FinancialYearId { get; set; }

    public string? InvoiceType { get; set; }

    public string? Prefix { get; set; }

    public int? CurrentNumber { get; set; }

    public bool? ResetYearly { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual FinancialYear FinancialYear { get; set; } = null!;
}
