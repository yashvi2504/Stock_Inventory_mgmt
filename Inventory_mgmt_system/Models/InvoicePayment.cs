using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class InvoicePayment
{
    public int PaymentId { get; set; }

    public int SalesInvoiceId { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? PaymentMode { get; set; }

    public decimal? AmountPaid { get; set; }

    public string? ReferenceNumber { get; set; }

    public virtual SalesInvoice? SalesInvoice { get; set; } = null!;
}
