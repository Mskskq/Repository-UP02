using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly? DataOrder { get; set; }

    public DateOnly? DataDeleviry { get; set; }

    public int? AdresId { get; set; }

    public int? UserId { get; set; }

    public int? CodeTovar { get; set; }

    public int? StatusId { get; set; }

    public virtual Adre? Adres { get; set; }

    public virtual ICollection<OrderTovar> OrderTovars { get; set; } = new List<OrderTovar>();

    public virtual Status? Status { get; set; }

    public virtual User? User { get; set; }
}
