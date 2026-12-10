using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Web.DTOs
{
    // o que a API recebe no POST/PUT
    public class AnimalRequestDto
    {
        [Required]
        [StringLength(60)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string Especie { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }

        public decimal Peso { get; set; }

        public int TutorId { get; set; }

        public Animal ParaEntidade()
        {
            return new Animal
            {
                Nome = Nome,
                Especie = Especie,
                DataNascimento = DataNascimento,
                Peso = Peso,
                TutorId = TutorId
            };
        }
    }

    // o que a API devolve (sem a entidade Tutor inteira pra não dar loop no JSON)
    public class AnimalResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Especie { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public decimal Peso { get; set; }
        public int TutorId { get; set; }
        public string? TutorNome { get; set; }

        public static AnimalResponseDto DeEntidade(Animal a)
        {
            return new AnimalResponseDto
            {
                Id = a.Id,
                Nome = a.Nome,
                Especie = a.Especie,
                DataNascimento = a.DataNascimento,
                Peso = a.Peso,
                TutorId = a.TutorId,
                TutorNome = a.Tutor?.Nome
            };
        }
    }
}
