using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class Module
{
    public int ModuleId { get; set; }

    public string? TitleModule { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual ICollection<UsersModule> UsersModules { get; set; } = new List<UsersModule>();

    public virtual ICollection<UsersModulesRole> UsersModulesRoles { get; set; } = new List<UsersModulesRole>();
}
