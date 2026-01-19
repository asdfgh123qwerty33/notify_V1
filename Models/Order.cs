using System;
using System.Collections.Generic;

namespace notify_V1.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string UserId { get; set; } = null!;

    public string? ProductName { get; set; }

    public string? Status { get; set; }

    public virtual User User { get; set; } = null!;
}
