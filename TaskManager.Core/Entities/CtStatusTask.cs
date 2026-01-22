using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class CtStatusTask
{
    public int StatusTaskId { get; set; }

    public string? TitleTask { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();

    public virtual ICollection<TasksDetail> TasksDetails { get; set; } = new List<TasksDetail>();
}
