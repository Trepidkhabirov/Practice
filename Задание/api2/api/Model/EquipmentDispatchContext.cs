using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace api.Model;

public partial class EquipmentDispatchContext : DbContext
{
    public EquipmentDispatchContext()
    {
    }

    public EquipmentDispatchContext(DbContextOptions<EquipmentDispatchContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accident> Accidents { get; set; }

    public virtual DbSet<Equipment> Equipment { get; set; }

    public virtual DbSet<EventLog> EventLogs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;database=equipment_dispatch;password=1234", Microsoft.EntityFrameworkCore.ServerVersion.Parse("13.1.2-mariadb"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Accident>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Accident");

            entity.HasIndex(e => e.EquipmentId, "fk_accident_equipment");

            entity.HasIndex(e => e.RegisteredBy, "fk_accident_user");

            entity.HasIndex(e => e.Status, "idx_accident_stat");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.ClosedAt)
                .HasColumnType("datetime")
                .HasColumnName("closed_at");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.EquipmentId)
                .HasColumnType("int(11)")
                .HasColumnName("equipment_id");
            entity.Property(e => e.RegisteredAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("registered_at");
            entity.Property(e => e.RegisteredBy)
                .HasColumnType("int(11)")
                .HasColumnName("registered_by");
            entity.Property(e => e.Severity)
                .HasColumnType("enum('Низкая','Средняя','Высокая','Критическая')")
                .HasColumnName("severity");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'Открыта'")
                .HasColumnType("enum('Открыта','В работе','Устранена')")
                .HasColumnName("status");

            entity.HasOne(d => d.Equipment).WithMany(p => p.Accidents)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_accident_equipment");

            entity.HasOne(d => d.RegisteredByNavigation).WithMany(p => p.Accidents)
                .HasForeignKey(d => d.RegisteredBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_accident_user");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.HasIndex(e => e.Code, "code").IsUnique();

            entity.HasIndex(e => e.CurrentStateId, "fk_equipment_state");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(30)
                .HasColumnName("code");
            entity.Property(e => e.CurrentStateId)
                .HasColumnType("int(11)")
                .HasColumnName("current_state_id");
            entity.Property(e => e.Location)
                .HasMaxLength(150)
                .HasColumnName("location");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");

            entity.HasOne(d => d.CurrentState).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.CurrentStateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_equipment_state");
        });

        modelBuilder.Entity<EventLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("EventLog");

            entity.HasIndex(e => e.NewStateId, "fk_log_new_state");

            entity.HasIndex(e => e.OldStateId, "fk_log_old_state");

            entity.HasIndex(e => e.UserId, "fk_log_user");

            entity.HasIndex(e => e.CreatedAt, "idx_log_created");

            entity.HasIndex(e => e.EquipmentId, "idx_log_equipment");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasColumnName("description");
            entity.Property(e => e.EquipmentId)
                .HasColumnType("int(11)")
                .HasColumnName("equipment_id");
            entity.Property(e => e.EventType)
                .HasColumnType("enum('Смена состояния','Авария зарегистрирована','Авария закрыта')")
                .HasColumnName("event_type");
            entity.Property(e => e.NewStateId)
                .HasColumnType("int(11)")
                .HasColumnName("new_state_id");
            entity.Property(e => e.OldStateId)
                .HasColumnType("int(11)")
                .HasColumnName("old_state_id");
            entity.Property(e => e.UserId)
                .HasColumnType("int(11)")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Equipment).WithMany(p => p.EventLogs)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_log_equipment");

            entity.HasOne(d => d.NewState).WithMany(p => p.EventLogNewStates)
                .HasForeignKey(d => d.NewStateId)
                .HasConstraintName("fk_log_new_state");

            entity.HasOne(d => d.OldState).WithMany(p => p.EventLogOldStates)
                .HasForeignKey(d => d.OldStateId)
                .HasConstraintName("fk_log_old_state");

            entity.HasOne(d => d.User).WithMany(p => p.EventLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_log_user");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("State");

            entity.HasIndex(e => e.Name, "name").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("User");

            entity.HasIndex(e => e.RoleId, "fk_user_role");

            entity.HasIndex(e => e.Login, "login").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.RoleId)
                .HasColumnType("int(11)")
                .HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user_role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
