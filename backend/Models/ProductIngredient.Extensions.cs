using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class ProductIngredient
    {
        [ValidateNever]
        public virtual Product Product { get; set; } = null!;

        [ValidateNever]
        public virtual Ingredient Ingredient { get; set; } = null!;
    }
}
