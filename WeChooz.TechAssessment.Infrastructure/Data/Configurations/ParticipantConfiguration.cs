using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WeChooz.TechAssessment.Core.Domain.Entities;

namespace WeChooz.TechAssessment.Infrastructure.Data.Configurations;

public class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
{
    public void Configure(EntityTypeBuilder<Participant> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nom)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Prenom)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(p => p.NomEntreprise)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(p => new { p.SessionId, p.Email })
            .IsUnique();
    }
}
