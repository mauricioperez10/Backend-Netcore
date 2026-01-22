using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class User
{
    public int UserId { get; set; }

    public string? PasswordUser { get; set; }

    public string? FirstNames { get; set; }

    public string? LastNames { get; set; }

    public int? UserStatusId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public string? NameUser { get; set; }

    public virtual UsersStatus? UserStatus { get; set; }

    public virtual ICollection<UsersModule> UsersModules { get; set; } = new List<UsersModule>();

    public virtual ICollection<UsersModulesRole> UsersModulesRoles { get; set; } = new List<UsersModulesRole>();
}
