using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Order
    {
        [ValidateNever]
        public virtual Delivery? Delivery { get; set; }

        [ValidateNever]
        public virtual User Employee { get; set; } = null!;

        [ValidateNever]
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        [ValidateNever]
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        [ValidateNever]
        public virtual Table? Table { get; set; }

        [ValidateNever]
        public virtual User User { get; set; } = null!;
    }
}
