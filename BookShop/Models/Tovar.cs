using System;
using System.Collections.Generic;

namespace BookShop.Models;

public partial class Tovar
{
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string Backcround { get; set; } = "White";

    public int Id { get; set; }

    public string? Article { get; set; }

    public string? Name { get; set; }

    public int? IdUnit { get; set; }

    public decimal? Price { get; set; }

    public int? IdManufacturer { get; set; }

    public int? IdCategory { get; set; }

    public int? Sales { get; set; }

    public int? CountInCtock { get; set; }

    public string? Opisanie { get; set; }

    public string? Image { get; set; }

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual Manufacturer? IdManufacturerNavigation { get; set; }

    public virtual Unit? IdUnitNavigation { get; set; }

    public virtual ICollection<OrderSupplier> OrderSuppliers { get; set; } = new List<OrderSupplier>();

    public virtual ICollection<OrderTovar> OrderTovars { get; set; } = new List<OrderTovar>();
}
