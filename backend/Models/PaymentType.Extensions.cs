using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class PaymentType : IAuditableEntity<int>, ISoftDeletable<int>
    {
        [ValidateNever]
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
