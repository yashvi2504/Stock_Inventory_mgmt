namespace Inventory_mgmt_system.Models
{
    public class CustomerPendingDto
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public decimal PendingAmount { get; set; }
    }
}