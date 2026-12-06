using System;
using System.Collections.Generic;
using System.Linq;
using Vendinhas.Models;
using Vendinhas.Contexts;
using System.ComponentModel.DataAnnotations;

namespace Vendinhas.Services
{
    public class DividaService
    {
        //executa as validacoes
        public List<string> ValidarDivida(Divida divida)
        {
            var contexto = new ValidationContext(divida);
            var resultados = new List<ValidationResult>();

            Validator.TryValidateObject(
                divida,
                contexto,
                resultados,
                validateAllProperties : true
            );

            return resultados
                .Select(r => r.ErrorMessage ?? "Dados inválidos.")
                .ToList();
        }

        public List<Divida> ListarDividas(int clienteId)
        {
            //buysca as dividas ligadas ao cliente informado
            using (var banco = new VendinhaDbContext())
            {
                return banco.Dividas
                    .Where(d => d.ClientId == clienteId)
                    .ToList();
            }
        }

        public bool CadastrarDivida(Divida divida)
        {
            var erros = ValidarDivida(divida);

            if (erros.Any())
            {
                throw new ValidationException(
                    string.Join("\n", erros));
            }

            using (var banco = new VendinhaDbContext())
            {
                // verifica se o cliente existe
                bool clienteExiste = banco.Clientes
                        .Any(c => c.Id == divida.ClientId);

                if (!clienteExiste)
                {
                    throw new ValidationException(
                        "O cliente selecionado não existe.");
                }

                //ve se o cliente ja temum divida em aberto
                bool existeDivida = banco.Dividas
                    .Any(d => d.ClientId == divida.ClientId && !d.Paga);
                if (existeDivida)
                {
                    return false;
                }

                //defini os dados iniciais da divida
                divida.DataCriacao = DateTime.UtcNow;
                divida.Paga = false;
                divida.DataPagamento = null;

                //salva a divida no banco
                banco.Dividas.Add(divida);
                banco.SaveChanges();

                return true;
            }
        }

        public bool PagarDivida(int id)
        {
            using (var banco = new VendinhaDbContext())
            {
                //busca a divida pelo id
                var divida = banco.Dividas.FirstOrDefault(d => d.Id == id);

                if (divida == null)
                {
                    return false;
                }

                //nao deixa uma divida paga ser paga novamente
                if (divida.Paga)
                {
                    return false;
                }

                //marca divida como paaga e guarda a data
                divida.Paga = true;
                divida.DataPagamento = DateTime.UtcNow;

                banco.SaveChanges();

                return true;
            }
        }
    }
}