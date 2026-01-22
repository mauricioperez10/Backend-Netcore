using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class UsersModulesRole
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? ModuleId { get; set; }

    public int? RoleId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual Module? Module { get; set; }

    public virtual Role? Role { get; set; }

    public virtual User? User { get; set; }
}
