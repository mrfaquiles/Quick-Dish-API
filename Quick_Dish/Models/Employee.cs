using System;
using System.Collections.Generic;

namespace Quick_Dish.Models;

public partial class Employee
{
    public int Id { get; set; }

    public long UserId { get; set; }

    public string JobTitle { get; set; } = null!;

    public decimal Salary { get; set; }

    public DateOnly HireDate { get; set; }

    public DateOnly? TerminationDate { get; set; }

    public string? WorkSchedule { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<AccountsPayable> AccountsPayables { get; set; } = new List<AccountsPayable>();

    public virtual User User { get; set; } = null!;
}
