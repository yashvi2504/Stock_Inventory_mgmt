namespace Inventory_mgmt_system.Models
{
    public class InvoiceDropdownVM
    {
        public int SalesInvoiceId { get; set; }
        public string CustomerName { get; set; }
        public decimal PendingAmount { get; set; }
    }
}