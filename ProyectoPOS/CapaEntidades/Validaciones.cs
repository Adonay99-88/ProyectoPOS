using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ProyectoPOS.CapaEntidades
{
	public static class Validaciones
	{
		public static bool EsEntero(string s)
		{
			int numero;
			return int.TryParse(s, out numero);
		}

		public static bool EsDecimal(string s)
		{
			decimal numero;
			return decimal.TryParse(s, out numero);
		}


		//valida direccion de correo electronico

		public static bool EsCorreoValido (String email) { 
		 if(string.IsNullOrWhiteSpace(email))
		 return false;
		//EXPRESION REGULAR PARA VALIDAR EL FORMATO DEL CORREO ELECTRONICO
		var patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
			return Regex.IsMatch(email,patron);
		}
	}
}
