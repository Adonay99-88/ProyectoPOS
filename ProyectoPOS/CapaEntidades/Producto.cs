using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoPOS.CapaEntidades
{
	public class Producto //poner el nivel de acceso public
	{
		//Definir las propiedades de la clase Producto
		public int Id { get; set; }
		public string Nombre { get; set; }
		public string Descripcion { get; set; }
        public decimal Precio { get; set;}
		public int Stock { get; set; }
		public bool Estado { get; set;}
	}
}
