using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Street
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? CityId { get; set; }

    public virtual ICollection<Adre> Adres { get; set; } = new List<Adre>();

    public virtual City? City { get; set; }
}
