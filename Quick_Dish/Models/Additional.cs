using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Additional
{
    public long Id { get; set; }

    public long OrderItemId { get; set; }

    public int IngredientId { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Ingredient Ingredient { get; set; } = null!;

    public virtual OrderItem OrderItem { get; set; } = null!;
}
