using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class OrderTovar
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public int? TovarId { get; set; }

    public int? Count { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Tovar? Tovar { get; set; }
}
