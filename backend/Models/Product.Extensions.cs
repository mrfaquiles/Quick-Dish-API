namespace Quick_Dish.Models
{
    public partial class Product : IEntityWithId<int>, IAuditableEntity<int>, ISoftDeletable<int>
    {
    }
}
