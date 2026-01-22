using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class Role
{
    public int RoleId { get; set; }

    public string? TitleRole { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual ICollection<UsersModulesRole> UsersModulesRoles { get; set; } = new List<UsersModulesRole>();
}
