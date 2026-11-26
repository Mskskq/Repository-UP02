using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class User
{
    public int Id { get; set; }

    public int? RolesId { get; set; }

    public string? Lastname { get; set; }

    public string? Name { get; set; }

    public string? Surname { get; set; }

    public string? Login { get; set; }

    public string? Password { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Role? Roles { get; set; }
}
