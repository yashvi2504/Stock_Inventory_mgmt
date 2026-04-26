using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class SalesInvoice
{
    public int SalesInvoiceId { get; set; }

    public int CompanyId { get; set; }

    public int CustomerId { get; set; }

    public string? InvoiceNumber { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? Gstamount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TransportCharges { get; set; }

    public decimal? GrandTotal { get; set; }

    public string? PaymentStatus { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<InvoicePayment> InvoicePayments { get; set; } = new List<InvoicePayment>();

    public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new List<SalesInvoiceItem>();
}
