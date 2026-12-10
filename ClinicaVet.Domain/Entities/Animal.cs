using System.ComponentModel.DataAnnotations;

namespace ClinicaVet.Domain.Entities
{
    public class Animal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do animal")]
        [StringLength(60)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a espécie")]
        [StringLength(40)]
        [Display(Name = "Espécie")]
        public string Especie { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a data de nascimento")]
        [Display(Name = "Data de nascimento")]
        [DataType(DataType.Date)]
        public DateTime DataNascimento { get; set; }

        [Required(ErrorMessage = "Informe o peso")]
        [Display(Name = "Peso (kg)")]
        public decimal Peso { get; set; }

        [Required(ErrorMessage = "Selecione o tutor")]
        [Display(Name = "Tutor")]
        public int TutorId { get; set; }

        public Tutor? Tutor { get; set; }
    }
}
