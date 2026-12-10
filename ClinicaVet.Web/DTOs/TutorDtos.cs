using System.ComponentModel.DataAnnotations;
using ClinicaVet.Domain.Entities;

namespace ClinicaVet.Web.DTOs
{
    public class TutorRequestDto
    {
        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public Tutor ParaEntidade()
        {
            return new Tutor
            {
                Nome = Nome,
                Telefone = Telefone,
                Email = Email
            };
        }
    }

    public class TutorResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime DataCadastro { get; set; }

        public static TutorResponseDto DeEntidade(Tutor t)
        {
            return new TutorResponseDto
            {
                Id = t.Id,
                Nome = t.Nome,
                Telefone = t.Telefone,
                Email = t.Email,
                DataCadastro = t.DataCadastro
            };
        }
    }
}
