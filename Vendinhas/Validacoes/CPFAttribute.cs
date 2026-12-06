using System.ComponentModel.DataAnnotations;

namespace Vendinhas.Validacoes
{
	public class CPFAttribute : ValidationAttribute
	{
		public CPFAttribute()
		{
			ErrorMessage = "Informe um cpf válido.";
		}

		public override bool IsValid(object? value)
		{
			if (value == null)
				return false;

			return ValidarCPF.Validar(value.ToString() ?? "");
		}
	}
}
