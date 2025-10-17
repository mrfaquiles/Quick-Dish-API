using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Ingredient
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int UnitMeasureId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Quantity { get; set; }

    public decimal MinQuantity { get; set; }

    public decimal MaxQuantity { get; set; }

    public bool IsAdditional { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Additional> Additionals { get; set; } = new List<Additional>();

    public virtual ICollection<IngredientsMovement> IngredientsMovements { get; set; } = new List<IngredientsMovement>();

    public virtual ICollection<ProductIngredient> ProductIngredients { get; set; } = new List<ProductIngredient>();

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual UnitMeasure UnitMeasure { get; set; } = null!;
}
