using ProyectoPOS.CapaEntidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS.CapaPresentacion
{
	public partial class frmProducto : Form
	{
		public frmProducto()
		{
			InitializeComponent();
		}

		//creacion de una lista estatica que simulara la DB

		public static List<Producto> listaProductos = new List<Producto>();



		private void label3_Click(object sender, EventArgs e)
		{

		}

		private void frmProducto_Load(object sender, EventArgs e)
		{
			//Cargar los datos iniciales
			if (!listaProductos.Any()) {

				listaProductos.Add(new Producto 
				{ 
					Id = 1,
					Nombre = "Cafe Borbon",
					Descripcion = "Importado", 
					Precio = 10.5m, 
					Stock = 100, 
					Estado = true 
				});
				
				
	
				listaProductos.Add(new Producto
				{
					Id = 2,
					Nombre = "Cafe Gourmet ",
					Descripcion = "Importado",
					Precio = 20.0m,
					Stock = 20,
					Estado = true
				});
				listaProductos.Add(new Producto
				{
					Id = 2,
					Nombre = "Chesscake",
					Descripcion = "Importado",
					Precio = 15.75m,
					Stock = 75,
					Estado = true
				});
			}

			RefrescarGrid();
		}



		private void RefrescarGrid() { 
		  dgvProductos.DataSource = null;
		  dgvProductos.DataSource = listaProductos;
		}

		private void btnNuevo_Click(object sender, EventArgs e)
		{
			//Validaciones Rapida 
			if (string.IsNullOrWhiteSpace(TxtNombre.Text)) {
				MessageBox.Show("EL nombre del producto es obligatorio.", "Error", 
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			TxtNombre.Focus();
			return;
			}
			if (!Validaciones.EsDecimal(TxtPrecio.Text))
			{
				MessageBox.Show("EL precio del producto debe ser un valor nùmerico.", "Error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				TxtPrecio.Focus();
				return;
			}
			if (!Validaciones.EsEntero(TxtStock.Text))
			{
				MessageBox.Show("EL stock del producto debe ser un valor entero.", "Error", 
					MessageBoxButtons.OK, MessageBoxIcon.Error);
				TxtStock.Focus();
				return;
			}

		}
	}
}

