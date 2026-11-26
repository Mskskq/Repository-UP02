using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Role
{
    public int Id { get; set; }

    public string? Names { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
