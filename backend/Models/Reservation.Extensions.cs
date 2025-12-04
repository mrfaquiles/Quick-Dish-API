using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace Quick_Dish.Models
{
    public partial class Reservation : IEntityWithId<long>, IAuditableEntity<long>, ISoftDeletable<long>
    {
        [ValidateNever]
        public virtual Table Table { get; set; } = null!;

        [ValidateNever]
        public virtual User User { get; set; } = null!;
    }
}
