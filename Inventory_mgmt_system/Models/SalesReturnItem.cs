using System;

namespace Inventory_mgmt_system.Models
{
    public partial class SalesReturnItem
    {
        public int SalesReturnItemId { get; set; }

        public int SalesReturnId { get; set; }

        public int SalesInvoiceItemId { get; set; }

        public int VariantId { get; set; }

        public int ReturnQty { get; set; }

        public decimal ReturnRate { get; set; }

        public virtual SalesReturn? SalesReturn { get; set; }
    }
}