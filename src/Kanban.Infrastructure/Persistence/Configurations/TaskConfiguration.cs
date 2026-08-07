using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DomainTask = Kanban.Domain.Entities.ColumnTask;

namespace Kanban.Infrastructure.Persistence.Configurations;

public sealed class TaskConfiguration : IEntityTypeConfiguration<DomainTask>
{
    public void Configure(EntityTypeBuilder<DomainTask> builder)
    {
        builder.ToTable("tareas");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(t => t.Title)
            .HasColumnName("titulo")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(t => t.Description)
            .HasColumnName("descripcion")
            .HasColumnType("text");

        builder.Property(t => t.PriorityId)
            .HasColumnName("prioridad_id")
            .IsRequired();

        builder.Property(t => t.UserId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(t => t.ColumnId)
            .HasColumnName("columna_id")
            .IsRequired();

        builder.Property(t => t.Order)
            .HasColumnName("orden")
            .IsRequired();

        builder.Property(t => t.CreatedAt)
            .HasColumnName("fecha_creacion");

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("fecha_actualizacion");

        builder.HasOne(t => t.Priority)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.PriorityId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.User)
            .WithMany(u => u.Tasks)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Column)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.ColumnId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
