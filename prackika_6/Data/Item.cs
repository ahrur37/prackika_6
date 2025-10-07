using System;
using System.Collections.Generic;

namespace prackika_6.Data;

public partial class Item
{
    public int IdItem { get; set; }

    public string? NameItem { get; set; }

    public string? Description { get; set; }

    public decimal? Cost { get; set; }

    public byte[]? ItemPhoto { get; set; }
}
