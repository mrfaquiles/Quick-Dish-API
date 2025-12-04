namespace Quick_Dish.Models
{
    public interface IEntityWithId<TKey>
    {
        TKey Id { get; set; }
    }

    public interface IEntityWithId : IEntityWithId<int> { }

    public interface IAuditableEntity<TKey> : IEntityWithId<TKey>
    {
        DateTime CreatedAt { get; set; }
        DateTime UpdatedAt { get; set; }
    }

    public interface ISoftDeletable<TKey> : IEntityWithId<TKey>
    {
        DateTime? DeletedAt { get; set; }
    }
}
