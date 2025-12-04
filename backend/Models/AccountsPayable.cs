using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class AccountsPayable
{
    public long Id { get; set; }

    public int? EmployeeId { get; set; }

    public long? PurchaseId { get; set; }

    public long PayableId { get; set; }

    public string PayableType { get; set; } = null!;

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public DateOnly DueDate { get; set; }

    public DateTime? PaidAt { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual SupplierPurchase? Purchase { get; set; }
}
