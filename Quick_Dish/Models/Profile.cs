using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Profile
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public bool? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<ProfilePermission> ProfilePermissions { get; set; } = new List<ProfilePermission>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
