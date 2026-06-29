namespace Inventory_mgmt_system.Models
{
    public class CustomerPaymentDto
    {
        public int CustomerId { get; set; }

        public decimal AmountPaid { get; set; }

        public string PaymentMode { get; set; }
    }
}