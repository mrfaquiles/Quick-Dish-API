using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Table
{
    public int Id { get; set; }

    public int Number { get; set; }

    public sbyte Capacity { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
