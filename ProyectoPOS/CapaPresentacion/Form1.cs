using ProyectoPOS.CapaPresentacion;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoPOS
{
	public partial class FrmMenuPrincipal : Form
	{
		public FrmMenuPrincipal()
		{
			InitializeComponent();
		}

		private void reportToolStripMenuItem_Click(object sender, EventArgs e)
		{

		}

		private void cierreDeCaToolStripMenuItem_Click(object sender, EventArgs e)
		{

		}

		private void panelCentral_Paint(object sender, PaintEventArgs e)
		{

		}

		private void btnVentaRapida_Click(object sender, EventArgs e)
		{

		}

		private void btnClientes_Click(object sender, EventArgs e)
		{

		}

		private void btnProductos_Click(object sender, EventArgs e)
		{
			frmProducto frm = new frmProducto();
			frm.ShowDialog();
		}
	
	}
}
