using System.Collections.Generic;
using System.Linq;
using Vendinhas.Models;
using Vendinhas.Contexts;
using System.ComponentModel.DataAnnotations;

using System;


namespace Vendinhas.Services
{
    public class ClienteService
    {
        public List<string> ValidarCliente(Cliente cliente)
        {
            var contexto = new ValidationContext(cliente);
            var resultados = new List<ValidationResult>();

            //executa validacoes dos atributos do model
             Validator.TryValidateObject(
                cliente,
                contexto,
                resultados,
                validateAllProperties: true
             );

            //verifica se o nome tem apenas letras
            bool nomeValido = cliente.NomeCompleto
                .All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'');
            if (!nomeValido)
            {
                resultados.Add(new ValidationResult(
                    "O nome deve conter apenas letras."));
            }

            // verifica a data de nascimento
            if (cliente.DataNascimento.Date > DateTime.Today)
            {
                resultados.Add(new ValidationResult(
                    "A data de nascimento é inválida."
                ));
            }
            else
            {
                //calcula idade
                int idade = DateTime.Today.Year - cliente.DataNascimento.Year;

                if (cliente.DataNascimento.Date > DateTime.Today.AddYears(-idade))
                {
                    idade--;
                }

                //ve se o cliente tem mais de 18 anos
                if (idade < 18)
                {
                    resultados.Add(new ValidationResult(
                        "O cliente deve ter pelo menos 18 anos."));
                }
            }

            return resultados
                .Select(r => r.ErrorMessage ?? "Dados inválidos.")
                .ToList();
        }

        // calcula o total da divida de cada cliente
        public List<Cliente> ListarClientes()
        {
            using (var banco = new VendinhaDbContext())
            {
                var clientes = banco.Clientes.ToList();

                foreach (var cliente in clientes)
                {
                    cliente.TotalDividas = banco.Dividas
                        .Where(d => d.ClientId == cliente.Id)
                        .Sum(d => (decimal?)d.Valor) ?? 0;
                }

                return clientes
                    .OrderByDescending(c => c.TotalDividas)
                    .ToList();
            }
        }

        //busca o id do cliente
        public Cliente? BuscarCliente(int id)
        {
            using (var banco = new VendinhaDbContext())
            {
                return banco.Clientes.FirstOrDefault(c => c.Id == id);
            }
        }

        //cadastra e verifica se o cpf é duplicado
        public bool CadastrarCliente(Cliente cliente)
        {
            //remove os espacos antes antes e depois do email
            cliente.Email = cliente.Email?.Trim() ?? "";

            // executar validacoes
            var erros = ValidarCliente(cliente);

            if (erros.Any())
            {
                throw new ValidationException(
                    string.Join("\n", erros)
                 );
            }

            using (var banco = new VendinhaDbContext())
            {
                //ve se tem um cliente com essse cpf
                bool existe = banco.Clientes.Any(c => c.CPF == cliente.CPF);

                if (existe)
                {
                    return false;
                }

                banco.Clientes.Add(cliente);
                banco.SaveChanges();

                return true;
            }
        }

        public bool AtualizarCliente(Cliente cliente)
        {
            //remove os espacos antes e depois do email tbm
            cliente.Email = cliente.Email?.Trim() ?? "";

            //executa as validacoes
            var erros = ValidarCliente(cliente);

            if (erros.Any())
            {
                throw new ValidationException(
                    string.Join("\n", erros)
                );
            }

            using (var banco = new VendinhaDbContext())
            {
                //ve se ja tem algume com esse cpf
                bool existe = banco.Clientes.Any(c => 
                    c.CPF == cliente.CPF && c.Id != cliente.Id);

                if (existe)
                {
                    return false;
                }

                //busca o cliente q vai ser atualizado
                var clienteBanco = banco.Clientes.FirstOrDefault(c => 
                    c.Id == cliente.Id);

                if (clienteBanco == null)
                {
                    return false;
                }

                //atualiza os dados do cliente
                clienteBanco.NomeCompleto = cliente.NomeCompleto;
                clienteBanco.CPF = cliente.CPF;
                clienteBanco.DataNascimento = cliente.DataNascimento;
                clienteBanco.Email = cliente.Email;

                banco.SaveChanges();

                return true;
            }
        }

        public bool ExcluirCliente(int id)
        {
            using (var banco = new VendinhaDbContext())
            {
                var cliente = banco.Clientes.FirstOrDefault(c => c.Id == id);

                if (cliente == null)
                {
                    return false;
                }

                //Ve se o cliente possui uma divida cadastrada
                //e se tiver nao deixa excuir
                bool possuiDividas = banco.Dividas.Any(d => d.ClientId == id);

                if (possuiDividas)
                    return false;

                banco.Clientes.Remove(cliente);
                banco.SaveChanges();

                return true;
            }
        }
    }
}