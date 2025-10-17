using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Review
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public sbyte Rating { get; set; }

    public string? Comment { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual User User { get; set; } = null!;
}
