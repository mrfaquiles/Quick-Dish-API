using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Additional
    {
        [ValidateNever]
        public virtual Ingredient Ingredient { get; set; } = null!;

        [ValidateNever]
        public virtual OrderItem OrderItem { get; set; } = null!;
    }
}
