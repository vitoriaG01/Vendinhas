using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Vendinhas.Validacoes
{
    public static class ValidarCPF
    {
        public static bool Validar(string cpf)
        {
            //ve se o cpf esta vazio
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            //remove tracos e caracteres q nao sejam os numeros
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            if (cpf.Length != 11)
                return false;

            if (cpf.Distinct().Count() == 1)
                return false;

            int[] numeros = cpf.Select(
                c => int.Parse(c.ToString())
                ).ToArray();

            int soma = 0;

            for (int i = 0; i < 9; i++)
            {
                soma += numeros[i] * (10 - i);
            }

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if (numeros[9] != digito1)
                return false;

            soma = 0;

            for (int i = 0; i < 10; i++)
            {
                soma += numeros[i] * (11 - i);
            }

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return numeros[10] == digito2;
        }
    }
}
