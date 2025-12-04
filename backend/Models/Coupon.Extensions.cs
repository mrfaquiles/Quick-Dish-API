using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Coupon : IAuditableEntity<int>, ISoftDeletable<int>
    {
        [ValidateNever]
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
