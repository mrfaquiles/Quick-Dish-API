using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Reservation
{
    public long Id { get; set; }

    public int TableId { get; set; }

    public long UserId { get; set; }

    public DateOnly ReservationDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int GuestsCount { get; set; }

    public string? Notes { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Table Table { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
