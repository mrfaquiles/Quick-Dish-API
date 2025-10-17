using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class ProfilePermission
{
    public int Id { get; set; }

    public int ProfileId { get; set; }

    public int PermissionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual Permission Permission { get; set; } = null!;

    public virtual Profile Profile { get; set; } = null!;
}
