using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models
{
    public partial class Ledger
    {
        public int LedgerId { get; set; }

        public int CompanyId { get; set; }

        public string? LedgerName { get; set; }

        public string? LedgerType { get; set; }

        public int? ReferenceId { get; set; }

        public decimal? OpeningBalance { get; set; }

        // 🔥 REQUIRED (YOU WERE MISSING THIS)
        public virtual Company Company { get; set; } = null!;

        public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

        public virtual ICollection<LedgerTransaction> LedgerTransactions { get; set; } = new List<LedgerTransaction>();
    }
}