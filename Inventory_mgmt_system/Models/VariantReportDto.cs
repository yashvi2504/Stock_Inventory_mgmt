namespace Inventory_mgmt_system.Models
{
    public class VariantReportDto
    {
        public string VariantName { get; set; }
        public string ProductName { get; set; }
        public string CustomerName { get; set; }

        public int TotalQty { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AvgRate { get; set; }
        public DateTime? LastPurchaseDate { get; set; }

        // TEMP (since no cost price in DB)
        public decimal Profit { get; set; }
    }
}