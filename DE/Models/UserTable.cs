using System;
using System.Collections.Generic;

namespace DE.Models;

public partial class UserTable
{
    public string Role { get; set; } = null!;

    public string Fullname { get; set; } = null!;

    public string Login { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
