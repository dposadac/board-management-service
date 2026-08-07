using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(u => u.Name)
            .HasColumnName("nombre")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(u => u.Email)
            .HasColumnName("correo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(u => u.PasswordHash)
            .HasColumnName("contraseña")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(u => u.CreatedAt)
            .HasColumnName("fecha_creacion")
            .IsRequired();

        builder.Property(u => u.UpdatedAt)
            .HasColumnName("fecha_actualizacion");

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("ix_usuarios_correo");

        builder.HasMany(u => u.Tasks)
            .WithOne(t => t.User)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.Projects)
            .WithMany(p => p.Users)
            .UsingEntity<UserProject>(
                r => r.HasOne(up => up.Project).WithMany().HasForeignKey(up => up.ProjectId),
                l => l.HasOne(up => up.User).WithMany().HasForeignKey(up => up.UserId),
                j =>
                {
                    j.ToTable("usuarios_proyectos");
                    j.HasKey(up => new { up.UserId, up.ProjectId });
                    j.Property(up => up.UserId).HasColumnName("usuario_id");
                    j.Property(up => up.ProjectId).HasColumnName("proyecto_id");
                });
    }
}
