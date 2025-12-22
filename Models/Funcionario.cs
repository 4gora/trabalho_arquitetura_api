using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace trabalho_api.Models
{
    public class Funcionario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(14)]
        public string Cpf { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string? Cargo { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salario { get; set; }

        [ForeignKey("Empresa")]
        public int EmpresaId { get; set; }

        [JsonIgnore] // evitar erros de consulta e cadastro
        public Empresa? Empresa { get; set; }
    }
}