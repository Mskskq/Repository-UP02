using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Adre
{
    public int Id { get; set; }

    public string? MailHouse { get; set; }

    public int? StreatId { get; set; }

    public string? NumberHouse { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Street? Streat { get; set; }
}
