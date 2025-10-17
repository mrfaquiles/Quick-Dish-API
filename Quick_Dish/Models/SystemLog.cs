using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class SystemLog
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string Action { get; set; } = null!;

    public string? OldData { get; set; }

    public string? NewData { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
