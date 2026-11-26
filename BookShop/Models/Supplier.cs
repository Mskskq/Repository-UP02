using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Supplier
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<OrderSupplier> OrderSuppliers { get; set; } = new List<OrderSupplier>();
}
