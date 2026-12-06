using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Vendinhas.Validacoes
{
	public class EmailOpcionalAttribute : ValidationAttribute
	{
        public EmailOpcionalAttribute()
        {
			ErrorMessage = "Informe um e-mail válido.";
		}

		public override bool IsValid(object? value)
		{
			if (value == null ||
				string.IsNullOrWhiteSpace(value.ToString()))
			{
				return true;
			}

			string email = value.ToString()!.Trim();

            return Regex.IsMatch(
                email,
                @"^[^@\s,]+@[^@\s,.]+(\.[^@\s,.]+)+$",
				RegexOptions.IgnoreCase
            );
        }
	}
}
