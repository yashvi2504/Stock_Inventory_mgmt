namespace Inventory_mgmt_system.Models
{
    public class CustomerStatementDto
    {
        public DateTime? Date { get; set; }

        public string Type { get; set; }

        public string ReferenceNo { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public decimal Balance { get; set; }
    }
}