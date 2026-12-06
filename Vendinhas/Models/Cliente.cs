using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Vendinhas.Validacoes;

namespace Vendinhas.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        public string NomeCompleto { get; set; } = "";

        [Required(ErrorMessage = "O CPF é obrigatório")]
        [CPF]
        public string CPF { get; set; } = "";

        public DateTime DataNascimento { get; set; }

        [EmailOpcional]
        public string Email { get; set; } = "";

        [NotMapped]
        public decimal TotalDividas { get; set; }

        public int Idade
        {
            get
            {
                int idade = DateTime.Now.Year - DataNascimento.Year;

                if (DateTime.Now < DataNascimento.AddYears(idade))
                {
                    idade--;
                }

                return idade;
            }
        }
    }
}
