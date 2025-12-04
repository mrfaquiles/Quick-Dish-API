using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Quick_Dish.Models
{
    public partial class Employee : IAuditableEntity<int>, ISoftDeletable<int>
    {
        [ValidateNever]
        public virtual ICollection<AccountsPayable> AccountsPayables { get; set; } = new List<AccountsPayable>();

        [ValidateNever]
        public virtual User User { get; set; } = null!;
    }
}
