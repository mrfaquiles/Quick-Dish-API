using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Address
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public string? Zipcode { get; set; }

    public string Street { get; set; } = null!;

    public string? Number { get; set; }

    public string? Complement { get; set; }

    public string? Neighborhood { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? Reference { get; set; }

    public bool IsDefault { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    public virtual User User { get; set; } = null!;
}
