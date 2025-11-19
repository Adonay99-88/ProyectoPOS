namespace ProyectoPOS.CapaPresentacion
{
	partial class frmProducto
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.dgvProductos = new System.Windows.Forms.DataGridView();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.TxtId = new System.Windows.Forms.TextBox();
			this.TxtNombre = new System.Windows.Forms.TextBox();
			this.TxtDescripcion = new System.Windows.Forms.TextBox();
			this.TxtPrecio = new System.Windows.Forms.TextBox();
			this.TxtStock = new System.Windows.Forms.TextBox();
			this.chkEstado = new System.Windows.Forms.CheckBox();
			this.btnNuevo = new System.Windows.Forms.Button();
			this.btnEditar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiarCampos = new System.Windows.Forms.Button();
			this.btnVolver = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(169, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(354, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Control General de Productos";
			// 
			// dgvProductos
			// 
			this.dgvProductos.BackgroundColor = System.Drawing.Color.White;
			this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvProductos.GridColor = System.Drawing.Color.White;
			this.dgvProductos.Location = new System.Drawing.Point(12, 55);
			this.dgvProductos.Name = "dgvProductos";
			this.dgvProductos.RowHeadersWidth = 51;
			this.dgvProductos.RowTemplate.Height = 24;
			this.dgvProductos.Size = new System.Drawing.Size(667, 183);
			this.dgvProductos.TabIndex = 1;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.chkEstado);
			this.groupBox1.Controls.Add(this.TxtStock);
			this.groupBox1.Controls.Add(this.TxtPrecio);
			this.groupBox1.Controls.Add(this.TxtDescripcion);
			this.groupBox1.Controls.Add(this.TxtNombre);
			this.groupBox1.Controls.Add(this.TxtId);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Location = new System.Drawing.Point(12, 282);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(667, 359);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Producto";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(0, 75);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(81, 28);
			this.label2.TabIndex = 0;
			this.label2.Text = "Código:";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(0, 142);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(123, 28);
			this.label3.TabIndex = 1;
			this.label3.Text = "Descripción :";
			this.label3.Click += new System.EventHandler(this.label3_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(296, 72);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(89, 28);
			this.label4.TabIndex = 2;
			this.label4.Text = "Nombre:";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(0, 226);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(70, 28);
			this.label5.TabIndex = 3;
			this.label5.Text = "Precio:";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(0, 300);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(75, 28);
			this.label6.TabIndex = 4;
			this.label6.Text = "Estado:";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(321, 223);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(64, 28);
			this.label7.TabIndex = 5;
			this.label7.Text = "Stock:";
			// 
			// TxtId
			// 
			this.TxtId.Location = new System.Drawing.Point(87, 69);
			this.TxtId.Name = "TxtId";
			this.TxtId.ReadOnly = true;
			this.TxtId.Size = new System.Drawing.Size(146, 34);
			this.TxtId.TabIndex = 6;
			// 
			// TxtNombre
			// 
			this.TxtNombre.Location = new System.Drawing.Point(391, 69);
			this.TxtNombre.Name = "TxtNombre";
			this.TxtNombre.Size = new System.Drawing.Size(245, 34);
			this.TxtNombre.TabIndex = 7;
			// 
			// TxtDescripcion
			// 
			this.TxtDescripcion.Location = new System.Drawing.Point(135, 136);
			this.TxtDescripcion.Name = "TxtDescripcion";
			this.TxtDescripcion.Size = new System.Drawing.Size(501, 34);
			this.TxtDescripcion.TabIndex = 8;
			// 
			// TxtPrecio
			// 
			this.TxtPrecio.Location = new System.Drawing.Point(88, 220);
			this.TxtPrecio.Name = "TxtPrecio";
			this.TxtPrecio.Size = new System.Drawing.Size(202, 34);
			this.TxtPrecio.TabIndex = 9;
			// 
			// TxtStock
			// 
			this.TxtStock.Location = new System.Drawing.Point(391, 223);
			this.TxtStock.Name = "TxtStock";
			this.TxtStock.Size = new System.Drawing.Size(104, 34);
			this.TxtStock.TabIndex = 10;
			// 
			// chkEstado
			// 
			this.chkEstado.AutoSize = true;
			this.chkEstado.Location = new System.Drawing.Point(81, 300);
			this.chkEstado.Name = "chkEstado";
			this.chkEstado.Size = new System.Drawing.Size(167, 32);
			this.chkEstado.TabIndex = 11;
			this.chkEstado.Text = "Activo/Inactivo";
			this.chkEstado.UseVisualStyleBackColor = true;
			// 
			// btnNuevo
			// 
			this.btnNuevo.BackColor = System.Drawing.Color.Sienna;
			this.btnNuevo.Location = new System.Drawing.Point(686, 282);
			this.btnNuevo.Name = "btnNuevo";
			this.btnNuevo.Size = new System.Drawing.Size(186, 53);
			this.btnNuevo.TabIndex = 3;
			this.btnNuevo.Text = "Agregar Producto";
			this.btnNuevo.UseVisualStyleBackColor = false;
			this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
			// 
			// btnEditar
			// 
			this.btnEditar.BackColor = System.Drawing.Color.Sienna;
			this.btnEditar.Location = new System.Drawing.Point(686, 357);
			this.btnEditar.Name = "btnEditar";
			this.btnEditar.Size = new System.Drawing.Size(186, 53);
			this.btnEditar.TabIndex = 4;
			this.btnEditar.Text = "Modicar";
			this.btnEditar.UseVisualStyleBackColor = false;
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.Sienna;
			this.btnEliminar.Location = new System.Drawing.Point(686, 438);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(186, 53);
			this.btnEliminar.TabIndex = 5;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = false;
			// 
			// btnLimpiarCampos
			// 
			this.btnLimpiarCampos.BackColor = System.Drawing.Color.Sienna;
			this.btnLimpiarCampos.Location = new System.Drawing.Point(686, 511);
			this.btnLimpiarCampos.Name = "btnLimpiarCampos";
			this.btnLimpiarCampos.Size = new System.Drawing.Size(186, 53);
			this.btnLimpiarCampos.TabIndex = 6;
			this.btnLimpiarCampos.Text = "Limpiar Campos";
			this.btnLimpiarCampos.UseVisualStyleBackColor = false;
			// 
			// btnVolver
			// 
			this.btnVolver.BackColor = System.Drawing.Color.Sienna;
			this.btnVolver.Location = new System.Drawing.Point(685, 582);
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.Size = new System.Drawing.Size(186, 53);
			this.btnVolver.TabIndex = 7;
			this.btnVolver.Text = "Volver";
			this.btnVolver.UseVisualStyleBackColor = false;
			// 
			// frmProducto
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.PeachPuff;
			this.ClientSize = new System.Drawing.Size(884, 653);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.btnLimpiarCampos);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnEditar);
			this.Controls.Add(this.btnNuevo);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.dgvProductos);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
			this.Name = "frmProducto";
			this.Text = "Formulario Control de Productos";
			this.Load += new System.EventHandler(this.frmProducto_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.DataGridView dgvProductos;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox chkEstado;
		private System.Windows.Forms.TextBox TxtStock;
		private System.Windows.Forms.TextBox TxtPrecio;
		private System.Windows.Forms.TextBox TxtDescripcion;
		private System.Windows.Forms.TextBox TxtNombre;
		private System.Windows.Forms.TextBox TxtId;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Button btnNuevo;
		private System.Windows.Forms.Button btnEditar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnLimpiarCampos;
		private System.Windows.Forms.Button btnVolver;
	}
}