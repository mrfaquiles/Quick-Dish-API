using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Delivery
{
    public long Id { get; set; }

    public long AddressId { get; set; }

    public decimal? Price { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
