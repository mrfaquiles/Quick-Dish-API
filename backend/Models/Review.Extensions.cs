using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace Quick_Dish.Models
{
    public partial class Review : IEntityWithId<long>, IAuditableEntity<long>, ISoftDeletable<long>
    {
        [ValidateNever]
        public virtual User User { get; set; } = null!;
    }
}
