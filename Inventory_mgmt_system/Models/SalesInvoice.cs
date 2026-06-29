//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Inventory_mgmt_system.Models;

public partial class SalesInvoice
{
    public int SalesInvoiceId { get; set; }

    public int CompanyId { get; set; }

    public int CustomerId { get; set; }

    public string? InvoiceNumber { get; set; }
    public int? FinancialYearId { get; set; }
    public DateTime? InvoiceDate { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? Gstamount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public decimal? TransportCharges { get; set; }

    public decimal? GrandTotal { get; set; }

    public string? PaymentStatus { get; set; }
    [JsonIgnore]
    //[NotMapped]
    public virtual Company Company { get; set; } 

    [JsonIgnore]
    //[NotMapped]
    public virtual Customer Customer { get; set; }
    [JsonIgnore]
    public virtual FinancialYear FinancialYear { get; set; }
    [JsonIgnore]

    public virtual ICollection<InvoicePayment> InvoicePayments { get; set; } = new List<InvoicePayment>();
    [JsonIgnore]

    public virtual ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new List<SalesInvoiceItem>();
}
