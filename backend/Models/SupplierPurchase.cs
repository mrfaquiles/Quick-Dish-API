using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class SupplierPurchase
{
    public long Id { get; set; }

    public int SupplierId { get; set; }

    public string? InvoiceNumber { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<AccountsPayable> AccountsPayables { get; set; } = new List<AccountsPayable>();

    public virtual Supplier Supplier { get; set; } = null!;
}
