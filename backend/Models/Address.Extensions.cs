using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Address : IEntityWithId<long>, IAuditableEntity<long>, ISoftDeletable<long>
    {
        [ValidateNever]
        public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

        [ValidateNever]
        public virtual User User { get; set; } = null!;
    }
}
