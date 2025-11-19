namespace ProyectoPOS
{
	partial class FrmMenuPrincipal
	{
		/// <summary>
		/// Variable del diseñador necesaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Limpiar los recursos que se estén usando.
		/// </summary>
		/// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Código generado por el Diseñador de Windows Forms

		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido de este método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
			this.panelCentral = new System.Windows.Forms.Panel();
			this.LogoPOS = new System.Windows.Forms.PictureBox();
			this.gestiónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.productosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.agregarProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.verProducotosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.categoriasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.agregarCategoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.verCategoriaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.agregarClienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.verClientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.ventasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.registrarVentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.historialDeVentaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.reportesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.reportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.cierreDeCajaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.cierreDeCaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.MenuSuperior = new System.Windows.Forms.MenuStrip();
			this.panelIzquierdo = new System.Windows.Forms.Panel();
			this.btnSalir = new System.Windows.Forms.Button();
			this.btnCorteCaja = new System.Windows.Forms.Button();
			this.btnInventario = new System.Windows.Forms.Button();
			this.btnClientes = new System.Windows.Forms.Button();
			this.btnProductos = new System.Windows.Forms.Button();
			this.btnVentaRapida = new System.Windows.Forms.Button();
			this.panelCentral.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.LogoPOS)).BeginInit();
			this.MenuSuperior.SuspendLayout();
			this.panelIzquierdo.SuspendLayout();
			this.SuspendLayout();
			// 
			// panelCentral
			// 
			this.panelCentral.Controls.Add(this.LogoPOS);
			this.panelCentral.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panelCentral.Location = new System.Drawing.Point(263, 31);
			this.panelCentral.Name = "panelCentral";
			this.panelCentral.Size = new System.Drawing.Size(519, 522);
			this.panelCentral.TabIndex = 2;
			this.panelCentral.Paint += new System.Windows.Forms.PaintEventHandler(this.panelCentral_Paint);
			// 
			// LogoPOS
			// 
			this.LogoPOS.Image = ((System.Drawing.Image)(resources.GetObject("LogoPOS.Image")));
			this.LogoPOS.Location = new System.Drawing.Point(49, 55);
			this.LogoPOS.Name = "LogoPOS";
			this.LogoPOS.Size = new System.Drawing.Size(421, 390);
			this.LogoPOS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.LogoPOS.TabIndex = 0;
			this.LogoPOS.TabStop = false;
			// 
			// gestiónToolStripMenuItem
			// 
			this.gestiónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.productosToolStripMenuItem,
            this.categoriasToolStripMenuItem,
            this.clientesToolStripMenuItem});
			this.gestiónToolStripMenuItem.Name = "gestiónToolStripMenuItem";
			this.gestiónToolStripMenuItem.Size = new System.Drawing.Size(82, 27);
			this.gestiónToolStripMenuItem.Text = "Gestión";
			// 
			// productosToolStripMenuItem
			// 
			this.productosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarProductosToolStripMenuItem,
            this.verProducotosToolStripMenuItem});
			this.productosToolStripMenuItem.Name = "productosToolStripMenuItem";
			this.productosToolStripMenuItem.Size = new System.Drawing.Size(175, 28);
			this.productosToolStripMenuItem.Text = "Productos";
			// 
			// agregarProductosToolStripMenuItem
			// 
			this.agregarProductosToolStripMenuItem.Name = "agregarProductosToolStripMenuItem";
			this.agregarProductosToolStripMenuItem.Size = new System.Drawing.Size(237, 28);
			this.agregarProductosToolStripMenuItem.Text = "Agregar Productos";
			// 
			// verProducotosToolStripMenuItem
			// 
			this.verProducotosToolStripMenuItem.Name = "verProducotosToolStripMenuItem";
			this.verProducotosToolStripMenuItem.Size = new System.Drawing.Size(237, 28);
			this.verProducotosToolStripMenuItem.Text = "Ver Producotos";
			// 
			// categoriasToolStripMenuItem
			// 
			this.categoriasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarCategoriaToolStripMenuItem,
            this.verCategoriaToolStripMenuItem});
			this.categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
			this.categoriasToolStripMenuItem.Size = new System.Drawing.Size(175, 28);
			this.categoriasToolStripMenuItem.Text = "Categorias";
			// 
			// agregarCategoriaToolStripMenuItem
			// 
			this.agregarCategoriaToolStripMenuItem.Name = "agregarCategoriaToolStripMenuItem";
			this.agregarCategoriaToolStripMenuItem.Size = new System.Drawing.Size(234, 28);
			this.agregarCategoriaToolStripMenuItem.Text = "Agregar Categoria";
			// 
			// verCategoriaToolStripMenuItem
			// 
			this.verCategoriaToolStripMenuItem.Name = "verCategoriaToolStripMenuItem";
			this.verCategoriaToolStripMenuItem.Size = new System.Drawing.Size(234, 28);
			this.verCategoriaToolStripMenuItem.Text = "Ver Categoria";
			// 
			// clientesToolStripMenuItem
			// 
			this.clientesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarClienteToolStripMenuItem,
            this.verClientesToolStripMenuItem});
			this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
			this.clientesToolStripMenuItem.Size = new System.Drawing.Size(175, 28);
			this.clientesToolStripMenuItem.Text = "Clientes";
			// 
			// agregarClienteToolStripMenuItem
			// 
			this.agregarClienteToolStripMenuItem.Name = "agregarClienteToolStripMenuItem";
			this.agregarClienteToolStripMenuItem.Size = new System.Drawing.Size(213, 28);
			this.agregarClienteToolStripMenuItem.Text = "Agregar Cliente";
			// 
			// verClientesToolStripMenuItem
			// 
			this.verClientesToolStripMenuItem.Name = "verClientesToolStripMenuItem";
			this.verClientesToolStripMenuItem.Size = new System.Drawing.Size(213, 28);
			this.verClientesToolStripMenuItem.Text = "Ver Clientes";
			// 
			// ventasToolStripMenuItem
			// 
			this.ventasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.registrarVentaToolStripMenuItem,
            this.historialDeVentaToolStripMenuItem});
			this.ventasToolStripMenuItem.Name = "ventasToolStripMenuItem";
			this.ventasToolStripMenuItem.Size = new System.Drawing.Size(75, 27);
			this.ventasToolStripMenuItem.Text = "Ventas";
			// 
			// registrarVentaToolStripMenuItem
			// 
			this.registrarVentaToolStripMenuItem.Name = "registrarVentaToolStripMenuItem";
			this.registrarVentaToolStripMenuItem.Size = new System.Drawing.Size(229, 28);
			this.registrarVentaToolStripMenuItem.Text = "Registrar Venta";
			// 
			// historialDeVentaToolStripMenuItem
			// 
			this.historialDeVentaToolStripMenuItem.Name = "historialDeVentaToolStripMenuItem";
			this.historialDeVentaToolStripMenuItem.Size = new System.Drawing.Size(229, 28);
			this.historialDeVentaToolStripMenuItem.Text = "Historial de Venta";
			// 
			// reportesToolStripMenuItem
			// 
			this.reportesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reportToolStripMenuItem,
            this.cierreDeCajaToolStripMenuItem,
            this.cierreDeCaToolStripMenuItem});
			this.reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
			this.reportesToolStripMenuItem.Size = new System.Drawing.Size(91, 27);
			this.reportesToolStripMenuItem.Text = "Reportes";
			// 
			// reportToolStripMenuItem
			// 
			this.reportToolStripMenuItem.Name = "reportToolStripMenuItem";
			this.reportToolStripMenuItem.Size = new System.Drawing.Size(268, 28);
			this.reportToolStripMenuItem.Text = "Reporte Diario";
			this.reportToolStripMenuItem.Click += new System.EventHandler(this.reportToolStripMenuItem_Click);
			// 
			// cierreDeCajaToolStripMenuItem
			// 
			this.cierreDeCajaToolStripMenuItem.Name = "cierreDeCajaToolStripMenuItem";
			this.cierreDeCajaToolStripMenuItem.Size = new System.Drawing.Size(268, 28);
			this.cierreDeCajaToolStripMenuItem.Text = "Producto más Vendido";
			// 
			// cierreDeCaToolStripMenuItem
			// 
			this.cierreDeCaToolStripMenuItem.Name = "cierreDeCaToolStripMenuItem";
			this.cierreDeCaToolStripMenuItem.Size = new System.Drawing.Size(268, 28);
			this.cierreDeCaToolStripMenuItem.Text = "Cierre de Caja";
			this.cierreDeCaToolStripMenuItem.Click += new System.EventHandler(this.cierreDeCaToolStripMenuItem_Click);
			// 
			// salirToolStripMenuItem
			// 
			this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
			this.salirToolStripMenuItem.Size = new System.Drawing.Size(56, 27);
			this.salirToolStripMenuItem.Text = "Salir";
			// 
			// MenuSuperior
			// 
			this.MenuSuperior.BackColor = System.Drawing.Color.LightGray;
			this.MenuSuperior.Font = new System.Drawing.Font("Segoe UI", 10F);
			this.MenuSuperior.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.MenuSuperior.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gestiónToolStripMenuItem,
            this.ventasToolStripMenuItem,
            this.reportesToolStripMenuItem,
            this.salirToolStripMenuItem});
			this.MenuSuperior.Location = new System.Drawing.Point(0, 0);
			this.MenuSuperior.Name = "MenuSuperior";
			this.MenuSuperior.Size = new System.Drawing.Size(782, 31);
			this.MenuSuperior.TabIndex = 0;
			this.MenuSuperior.Text = "menuStrip1";
			// 
			// panelIzquierdo
			// 
			this.panelIzquierdo.BackColor = System.Drawing.Color.SaddleBrown;
			this.panelIzquierdo.Controls.Add(this.btnSalir);
			this.panelIzquierdo.Controls.Add(this.btnCorteCaja);
			this.panelIzquierdo.Controls.Add(this.btnInventario);
			this.panelIzquierdo.Controls.Add(this.btnClientes);
			this.panelIzquierdo.Controls.Add(this.btnProductos);
			this.panelIzquierdo.Controls.Add(this.btnVentaRapida);
			this.panelIzquierdo.Dock = System.Windows.Forms.DockStyle.Left;
			this.panelIzquierdo.Location = new System.Drawing.Point(0, 31);
			this.panelIzquierdo.Name = "panelIzquierdo";
			this.panelIzquierdo.Size = new System.Drawing.Size(263, 522);
			this.panelIzquierdo.TabIndex = 1;
			// 
			// btnSalir
			// 
			this.btnSalir.BackColor = System.Drawing.Color.Bisque;
			this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSalir.Image = ((System.Drawing.Image)(resources.GetObject("btnSalir.Image")));
			this.btnSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnSalir.Location = new System.Drawing.Point(33, 409);
			this.btnSalir.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(202, 55);
			this.btnSalir.TabIndex = 5;
			this.btnSalir.Text = "Salir";
			this.btnSalir.UseVisualStyleBackColor = false;
			// 
			// btnCorteCaja
			// 
			this.btnCorteCaja.BackColor = System.Drawing.Color.Bisque;
			this.btnCorteCaja.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnCorteCaja.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCorteCaja.Image = ((System.Drawing.Image)(resources.GetObject("btnCorteCaja.Image")));
			this.btnCorteCaja.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnCorteCaja.Location = new System.Drawing.Point(33, 334);
			this.btnCorteCaja.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnCorteCaja.Name = "btnCorteCaja";
			this.btnCorteCaja.Size = new System.Drawing.Size(202, 55);
			this.btnCorteCaja.TabIndex = 4;
			this.btnCorteCaja.Text = "         Corte  de Caja";
			this.btnCorteCaja.UseVisualStyleBackColor = false;
			// 
			// btnInventario
			// 
			this.btnInventario.BackColor = System.Drawing.Color.Bisque;
			this.btnInventario.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnInventario.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnInventario.ForeColor = System.Drawing.Color.Black;
			this.btnInventario.Image = ((System.Drawing.Image)(resources.GetObject("btnInventario.Image")));
			this.btnInventario.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnInventario.Location = new System.Drawing.Point(33, 259);
			this.btnInventario.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnInventario.Name = "btnInventario";
			this.btnInventario.Size = new System.Drawing.Size(202, 55);
			this.btnInventario.TabIndex = 3;
			this.btnInventario.Text = "  Inventarios";
			this.btnInventario.UseVisualStyleBackColor = false;
			// 
			// btnClientes
			// 
			this.btnClientes.BackColor = System.Drawing.Color.Bisque;
			this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnClientes.Image = ((System.Drawing.Image)(resources.GetObject("btnClientes.Image")));
			this.btnClientes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnClientes.Location = new System.Drawing.Point(33, 184);
			this.btnClientes.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnClientes.Name = "btnClientes";
			this.btnClientes.Size = new System.Drawing.Size(202, 55);
			this.btnClientes.TabIndex = 2;
			this.btnClientes.Text = "Clientes";
			this.btnClientes.UseVisualStyleBackColor = false;
			this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
			// 
			// btnProductos
			// 
			this.btnProductos.BackColor = System.Drawing.Color.Bisque;
			this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnProductos.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnProductos.Image = ((System.Drawing.Image)(resources.GetObject("btnProductos.Image")));
			this.btnProductos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnProductos.Location = new System.Drawing.Point(33, 109);
			this.btnProductos.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnProductos.Name = "btnProductos";
			this.btnProductos.Size = new System.Drawing.Size(202, 55);
			this.btnProductos.TabIndex = 1;
			this.btnProductos.Text = "  Productos";
			this.btnProductos.UseVisualStyleBackColor = false;
			this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
			// 
			// btnVentaRapida
			// 
			this.btnVentaRapida.BackColor = System.Drawing.Color.Bisque;
			this.btnVentaRapida.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnVentaRapida.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnVentaRapida.Image = ((System.Drawing.Image)(resources.GetObject("btnVentaRapida.Image")));
			this.btnVentaRapida.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnVentaRapida.Location = new System.Drawing.Point(33, 34);
			this.btnVentaRapida.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
			this.btnVentaRapida.Name = "btnVentaRapida";
			this.btnVentaRapida.Size = new System.Drawing.Size(202, 55);
			this.btnVentaRapida.TabIndex = 0;
			this.btnVentaRapida.Text = "       Venta Rápida";
			this.btnVentaRapida.UseVisualStyleBackColor = false;
			this.btnVentaRapida.Click += new System.EventHandler(this.btnVentaRapida_Click);
			// 
			// FrmMenuPrincipal
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			this.BackColor = System.Drawing.Color.White;
			this.ClientSize = new System.Drawing.Size(782, 553);
			this.Controls.Add(this.panelCentral);
			this.Controls.Add(this.panelIzquierdo);
			this.Controls.Add(this.MenuSuperior);
			this.MainMenuStrip = this.MenuSuperior;
			this.MaximizeBox = false;
			this.Name = "FrmMenuPrincipal";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Sistema POS Cafetería Dulce Aroma";
			this.panelCentral.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.LogoPOS)).EndInit();
			this.MenuSuperior.ResumeLayout(false);
			this.MenuSuperior.PerformLayout();
			this.panelIzquierdo.ResumeLayout(false);
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Panel panelCentral;
		private System.Windows.Forms.ToolStripMenuItem gestiónToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem productosToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem agregarProductosToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem verProducotosToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem agregarCategoriaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem verCategoriaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem agregarClienteToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem verClientesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem ventasToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem registrarVentaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem historialDeVentaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem reportesToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem reportToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem cierreDeCajaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem cierreDeCaToolStripMenuItem;
		private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
		private System.Windows.Forms.MenuStrip MenuSuperior;
		private System.Windows.Forms.Panel panelIzquierdo;
		private System.Windows.Forms.Button btnVentaRapida;
		private System.Windows.Forms.Button btnClientes;
		private System.Windows.Forms.Button btnProductos;
		private System.Windows.Forms.Button btnSalir;
		private System.Windows.Forms.Button btnCorteCaja;
		private System.Windows.Forms.Button btnInventario;
		private System.Windows.Forms.PictureBox LogoPOS;
	}
}

