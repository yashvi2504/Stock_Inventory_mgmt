using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class Expense
{
    public int ExpenseId { get; set; }

    public int CompanyId { get; set; }

    public int ExpenseHeadId { get; set; }

    public int LedgerId { get; set; }

    public DateTime? ExpenseDate { get; set; }

    public decimal? Amount { get; set; }

    public string? Description { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ExpenseHead ExpenseHead { get; set; } = null!;

    public virtual Ledger Ledger { get; set; } = null!;
}
