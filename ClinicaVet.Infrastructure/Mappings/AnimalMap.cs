using ClinicaVet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicaVet.Infrastructure.Mappings
{
    public class AnimalMap : IEntityTypeConfiguration<Animal>
    {
        public void Configure(EntityTypeBuilder<Animal> builder)
        {
            builder.ToTable("Animais");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Nome)
                .IsRequired()
                .HasMaxLength(60);

            builder.Property(a => a.Especie)
                .IsRequired()
                .HasMaxLength(40);

            // só a data, sem hora
            builder.Property(a => a.DataNascimento)
                .HasColumnType("date");

            builder.Property(a => a.Peso)
                .HasPrecision(6, 2);

            // relacionamento 1:N -> um tutor tem vários animais
            // Restrict pra não apagar os animais junto com o tutor
            builder.HasOne(a => a.Tutor)
                .WithMany(t => t.Animais)
                .HasForeignKey(a => a.TutorId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
