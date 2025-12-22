using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace trabalho_api.Models

{
    public class Empresa
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(18)]
        public string Cnpj { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string? Endereco { get; set; }

        public bool Ativa { get; set; } = true;

        public List<Funcionario> Funcionarios { get; set; } = new();
    }
}