using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class LedgerTransaction
{
    public int LedgerTransactionId { get; set; }

    public int CompanyId { get; set; }

    public int LedgerId { get; set; }

    public DateTime? TransactionDate { get; set; }

    public string? TransactionType { get; set; }

    public int? ReferenceId { get; set; }
    //public int CustomerId { get; set; } // 🔥 ADD THIS
    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public string? Description { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Ledger Ledger { get; set; } = null!;
}
