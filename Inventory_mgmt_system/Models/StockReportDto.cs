namespace Inventory_mgmt_system.Models
{
    public class StockReportDto
    {
        public string ProductName { get; set; }

        public string VariantName { get; set; }

        public int PurchasedQty { get; set; }

        public int SoldQty { get; set; }

        public int AvailableQty { get; set; }
    }
}