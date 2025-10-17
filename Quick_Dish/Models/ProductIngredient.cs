using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class ProductIngredient
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int IngredientId { get; set; }

    public decimal Quantity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Ingredient Ingredient { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
