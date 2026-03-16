using System.ComponentModel.DataAnnotations;

namespace AgendamentoDeHorariosPro.Models
{
    public class Profissional
    {
        [Key]
        public int Id { get; set; }
        public string Nome { get; set; }
        
        public string Profissao { get; set; }
        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "O CPF deve conter exatatamente 11 caracteres!")]
        public string Cpf { get; set; }
        [Phone]
        public string Telefone { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool Ativo { get; set; } = true;


    }
}
