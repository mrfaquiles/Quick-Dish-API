using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class OrderItem
    {
        [ValidateNever]
        public virtual ICollection<Additional> Additionals { get; set; } = new List<Additional>();

        [ValidateNever]
        public virtual Order Order { get; set; } = null!;

        [ValidateNever]
        public virtual Product Product { get; set; } = null!;
    }
}
