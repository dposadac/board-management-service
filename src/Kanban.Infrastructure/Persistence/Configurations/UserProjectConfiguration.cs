using Kanban.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanban.Infrastructure.Persistence.Configurations;

public sealed class UserProjectConfiguration : IEntityTypeConfiguration<UserProject>
{
    public void Configure(EntityTypeBuilder<UserProject> builder)
    {
        builder.ToTable("usuarios_proyectos");

        builder.HasKey(up => new { up.UserId, up.ProjectId });

        builder.Property(up => up.UserId)
            .HasColumnName("usuario_id")
            .IsRequired();

        builder.Property(up => up.ProjectId)
            .HasColumnName("proyecto_id")
            .IsRequired();

        builder.HasOne(up => up.User)
            .WithMany()
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(up => up.Project)
            .WithMany()
            .HasForeignKey(up => up.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
