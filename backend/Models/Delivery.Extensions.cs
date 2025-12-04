using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Delivery : IEntityWithId<long>, IAuditableEntity<long>, ISoftDeletable<long>
    {
        [ValidateNever]
        public virtual Address Address { get; set; } = null!;

        [ValidateNever]
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
