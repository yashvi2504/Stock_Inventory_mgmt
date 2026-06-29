namespace Inventory_mgmt_system.Models
{
    public class SupplierPendingDto
    {
        public int SupplierId { get; set; }

        public string? SupplierName { get; set; }

        public decimal PendingAmount { get; set; }
    }
}