using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Payment
{
    public long Id { get; set; }

    public long OrderId { get; set; }

    public int PaymentTypeId { get; set; }

    public int? CouponId { get; set; }

    public decimal Amount { get; set; }

    public bool Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Coupon? Coupon { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual PaymentType PaymentType { get; set; } = null!;
}
