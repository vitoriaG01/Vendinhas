using System;
using System.Data;
using System.ComponentModel.DataAnnotations;


namespace Vendinhas.Models
{
    public class Divida
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente válido.")]
        public int ClientId { get; set; }

        [Range(0.01, double.MaxValue,
            ErrorMessage = "Informe um valor maior que zero.")]
        public decimal Valor { get; set; }

        public bool Paga { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime? DataPagamento { get; set; }
    }
}
