using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class IngredientsMovement
{
    public long Id { get; set; }

    public int IngredientId { get; set; }

    public long UserId { get; set; }

    public string MovementType { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal PreviousQuantity { get; set; }

    public decimal TotalValue { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Ingredient Ingredient { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
