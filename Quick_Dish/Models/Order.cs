using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Order
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long EmployeeId { get; set; }

    public long? DeliveryId { get; set; }

    public int? TableId { get; set; }

    public string OrderType { get; set; } = null!;

    public string Status { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal Discount { get; set; }

    public decimal Total { get; set; }

    public string? Notes { get; set; }

    public int? PrepTimeMinutes { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public DateTime? ReadyAt { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Delivery? Delivery { get; set; }

    public virtual User Employee { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Table? Table { get; set; }

    public virtual User User { get; set; } = null!;
}
