using System.ComponentModel.DataAnnotations;

namespace ClinicaVet.Domain.Entities
{
    // Tutor = dono do animal
    public class Tutor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome")]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o telefone")]
        [StringLength(20)]
        public string Telefone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "E-mail inválido")]
        [StringLength(100)]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [Display(Name = "Data de cadastro")]
        public DateTime DataCadastro { get; set; }

        public ICollection<Animal> Animais { get; set; } = new List<Animal>();
    }
}
