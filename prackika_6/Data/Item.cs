using System;
using System.Collections.Generic;

namespace prackika_6.Data;

public partial class Item
{
    public int IdItems { get; set; }

    public string? NameItem { get; set; }

    public string? Description { get; set; }

    public int? Cost { get; set; }

    public virtual ICollection<Basket> Baskets { get; set; } = new List<Basket>();
}
