using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class ExpenseHead
{
    public int ExpenseHeadId { get; set; }

    public int CompanyId { get; set; }

    public string? ExpenseName { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
}
