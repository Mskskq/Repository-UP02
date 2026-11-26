using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class OrderSupplier
{
    public int Id { get; set; }

    public int? IdSupplier { get; set; }

    public int? OrderId { get; set; }

    public virtual Supplier? IdSupplierNavigation { get; set; }

    public virtual Tovar? Order { get; set; }
}
