using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Infrastructure.Data.Configurations;

public class CoursConfiguration : IEntityTypeConfiguration<Cours>
{
    public void Configure(EntityTypeBuilder<Cours> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Nom)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Chapo)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder.Property(c => c.Duree)
            .IsRequired();

        builder.Property(c => c.PopulationCible)
            .IsRequired();

        builder.Property(c => c.CapaciteMaximale)
            .IsRequired();

        builder.Property(c => c.FormateurNom)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.FormateurPrenom)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasMany(c => c.Sessions)
            .WithOne(s => s.Cours)
            .HasForeignKey(s => s.CoursId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
