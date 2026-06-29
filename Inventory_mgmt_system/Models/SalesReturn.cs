using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models
{
    public partial class SalesReturn
    {
        public int SalesReturnId { get; set; }

        public int SalesInvoiceId { get; set; }

        public int CustomerId { get; set; }

        public DateTime ReturnDate { get; set; }

        public decimal? ReturnAmount { get; set; }

        public string? Reason { get; set; }

        public virtual ICollection<SalesReturnItem> SalesReturnItems { get; set; }
            = new List<SalesReturnItem>();
    }
}