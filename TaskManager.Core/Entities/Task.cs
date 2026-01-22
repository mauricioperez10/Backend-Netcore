using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class Task
{
    public int TaskId { get; set; }

    public string? Title { get; set; }

    public int? StatusTaskId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public bool? IsCompleted { get; set; }

    public virtual CtStatusTask? StatusTask { get; set; }

    public virtual ICollection<TasksDetail> TasksDetails { get; set; } = new List<TasksDetail>();
}
