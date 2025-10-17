using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Permission
{
    public int Id { get; set; }

    public int PermissionGroupId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual PermissionGroup PermissionGroup { get; set; } = null!;

    public virtual ICollection<ProfilePermission> ProfilePermissions { get; set; } = new List<ProfilePermission>();
}
