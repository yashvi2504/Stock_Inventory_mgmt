namespace Inventory_mgmt_system.Models
{
    public class LedgerSummaryVM
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; } = "";
        public decimal Balance { get; set; }
    }
}