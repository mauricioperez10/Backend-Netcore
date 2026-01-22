using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TaskManager.Core.Entities;

namespace TaskManager.Infrastructure.Data;

public partial class TaskManagerDbContext : DbContext
{
    public TaskManagerDbContext()
    {
    }

    public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CtStatusTask> CtStatusTasks { get; set; }

    public virtual DbSet<Module> Modules { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Core.Entities.Task> Tasks { get; set; }

    public virtual DbSet<TasksDetail> TasksDetails { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UsersModule> UsersModules { get; set; }

    public virtual DbSet<UsersModulesRole> UsersModulesRoles { get; set; }

    public virtual DbSet<UsersStatus> UsersStatuses { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost;Database=TaskManager;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CtStatusTask>(entity =>
        {
            entity.HasKey(e => e.StatusTaskId).HasName("PK__CtStatus__4286FD0AA50AF7C3");

            entity.ToTable("CtStatusTask", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.TitleTask).HasMaxLength(100);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PK__Modules__2B7477A70383EDCB");

            entity.ToTable("Modules", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.TitleModule).HasMaxLength(100);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1AC5D5C01A");

            entity.ToTable("Roles", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.TitleRole).HasMaxLength(100);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);
        });

        modelBuilder.Entity<Core.Entities.Task>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PK__Tasks__7C6949B131B51BBA");

            entity.ToTable("Tasks", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsCompleted).HasComputedColumnSql("(case when [StatusTaskId]=(3) then CONVERT([bit],(1)) else CONVERT([bit],(0)) end)", false);
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(150);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);

            entity.HasOne(d => d.StatusTask).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.StatusTaskId)
                .HasConstraintName("FK_Tasks_Status");
        });

        modelBuilder.Entity<TasksDetail>(entity =>
        {
            entity.HasKey(e => e.DetailTaskId).HasName("PK__TasksDet__70106E23FF188B9A");

            entity.ToTable("TasksDetail", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);

            entity.HasOne(d => d.StatusTask).WithMany(p => p.TasksDetails)
                .HasForeignKey(d => d.StatusTaskId)
                .HasConstraintName("FK_Detail_Status");

            entity.HasOne(d => d.Task).WithMany(p => p.TasksDetails)
                .HasForeignKey(d => d.TaskId)
                .HasConstraintName("FK_Detail_Task");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CEC988702");

            entity.ToTable("Users", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FirstNames).HasMaxLength(200);
            entity.Property(e => e.LastNames).HasMaxLength(200);
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.NameUser).HasMaxLength(50);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);

            entity.HasOne(d => d.UserStatus).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserStatusId)
                .HasConstraintName("FK_Users_Status");
        });

        modelBuilder.Entity<UsersModule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UsersMod__3214EC072CB9B5DE");

            entity.ToTable("UsersModules", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.StatusUsersModules).HasDefaultValue(true);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);

            entity.HasOne(d => d.Module).WithMany(p => p.UsersModules)
                .HasForeignKey(d => d.ModuleId)
                .HasConstraintName("FK_UserMod_Module");

            entity.HasOne(d => d.User).WithMany(p => p.UsersModules)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserMod_User");
        });

        modelBuilder.Entity<UsersModulesRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UsersMod__3214EC0772D3D6F4");

            entity.ToTable("UsersModulesRoles", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);

            entity.HasOne(d => d.Module).WithMany(p => p.UsersModulesRoles)
                .HasForeignKey(d => d.ModuleId)
                .HasConstraintName("FK_UMR_Module");

            entity.HasOne(d => d.Role).WithMany(p => p.UsersModulesRoles)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_UMR_Role");

            entity.HasOne(d => d.User).WithMany(p => p.UsersModulesRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UMR_User");
        });

        modelBuilder.Entity<UsersStatus>(entity =>
        {
            entity.HasKey(e => e.UserStatusId).HasName("PK__UsersSta__A33F543A27D78C59");

            entity.ToTable("UsersStatus", "TaskManager");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ModifyAt).HasColumnType("datetime");
            entity.Property(e => e.TitleStatus).HasMaxLength(100);
            entity.Property(e => e.UserLogin).HasMaxLength(20);
            entity.Property(e => e.UserModify).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
