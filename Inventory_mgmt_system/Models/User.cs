using System;
using System.Collections.Generic;

namespace Inventory_mgmt_system.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;
    public string Role { get; set; } = "User"; // Admin / User
    public string PasswordHash { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>();
}
