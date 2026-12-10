using ClinicaVet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicaVet.Infrastructure.Mappings
{
    public class TutorMap : IEntityTypeConfiguration<Tutor>
    {
        public void Configure(EntityTypeBuilder<Tutor> builder)
        {
            builder.ToTable("Tutores");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Nome)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.Telefone)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(t => t.Email)
                .HasMaxLength(100);

            builder.Property(t => t.DataCadastro)
                .IsRequired();
        }
    }
}
