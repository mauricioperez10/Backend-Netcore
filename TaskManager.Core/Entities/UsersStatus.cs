using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class UsersStatus
{
    public int UserStatusId { get; set; }

    public string? TitleStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
