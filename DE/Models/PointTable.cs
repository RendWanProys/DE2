using System;
using System.Collections.Generic;

namespace DE.Models;

public partial class PointTable
{
    public int Orderpoint { get; set; }

    public string Addres { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
