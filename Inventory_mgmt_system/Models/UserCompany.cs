using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class UserCompany
{
    public int UserCompanyId { get; set; }

    public int UserId { get; set; }

    public int CompanyId { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
