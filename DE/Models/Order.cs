using System;
using System.Collections.Generic;

namespace DE.Models;

public partial class Order
{
    public int Orderid { get; set; }

    public int OrderNum { get; set; }

    public string Article { get; set; } = null!;

    public int Quantity { get; set; }

    public DateOnly Dateorder { get; set; }

    public DateOnly Datedelivery { get; set; }

    public int Orderpoint { get; set; }

    public string Login { get; set; } = null!;

    public int Code { get; set; }

    public string Status { get; set; } = null!;

    public virtual Tovar ArticleNavigation { get; set; } = null!;

    public virtual UserTable LoginNavigation { get; set; } = null!;

    public virtual PointTable OrderpointNavigation { get; set; } = null!;
}
