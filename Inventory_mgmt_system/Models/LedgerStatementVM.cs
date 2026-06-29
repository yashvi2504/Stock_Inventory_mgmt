namespace Inventory_mgmt_system.Models
{
    public class LedgerStatementVM
    {
        public DateTime? Date { get; set; }
        public string Particulars { get; set; } = "";
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal RunningBalance { get; set; }
    }
}