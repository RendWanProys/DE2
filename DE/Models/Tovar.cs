using System;
using System.Collections.Generic;

namespace DE.Models;

public partial class Tovar
{
    public string Article { get; set; } = null!;

    public string TovarrName { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public double Price { get; set; }

    public string Supplier { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public string Category { get; set; } = null!;

    public double? Discount { get; set; }

    public int? Quanity { get; set; }

    public string Descriptoin { get; set; } = null!;

    public string? Photo { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
