using System;
using System.Collections.Generic;

namespace TaskManager.Core.Entities;

public partial class TasksDetail
{
    public int DetailTaskId { get; set; }

    public int? TaskId { get; set; }

    public int? StatusTaskId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? UserLogin { get; set; }

    public DateTime? ModifyAt { get; set; }

    public string? UserModify { get; set; }

    public virtual CtStatusTask? StatusTask { get; set; }

    public virtual Task? Task { get; set; }
}
