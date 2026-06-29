using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Inventory_mgmt_system.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public int CompanyId { get; set; }

    public string? CustomerName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Gstnumber { get; set; }

    public decimal? CreditLimit { get; set; }

    public decimal? OpeningBalance { get; set; }
    [JsonIgnore]

    // 🔥 LINK TO LEDGER
    public int? LedgerId { get; set; }
    [JsonIgnore]

    public virtual Company? Company { get; set; } 
    [JsonIgnore]

    public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();
}
