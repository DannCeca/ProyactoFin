namespace ProyactoFin.Forms
{
    partial class FrmVenta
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
            cmbCliente = new ComboBox();
            cmbEmpleado = new ComboBox();
            cmbVehiculo = new ComboBox();
            cmbSucursal = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPrecio = new TextBox();
            label5 = new Label();
            label6 = new Label();
            cmbPago = new ComboBox();
            btnVender = new Button();
            btnFactura = new Button();
            btnAgregarVehiculo = new Button();
            dgvDetalle = new DataGridView();
            Vehiculo = new DataGridViewTextBoxColumn();
            VIN = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            IdVehiculo = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            label7 = new Label();
            txtTasa = new TextBox();
            label8 = new Label();
            nudPlazo = new NumericUpDown();
            grpCredito = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPlazo).BeginInit();
            grpCredito.SuspendLayout();
            SuspendLayout();
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(70, 82);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(151, 28);
            cmbCliente.TabIndex = 0;
            // 
            // cmbEmpleado
            // 
            cmbEmpleado.FormattingEnabled = true;
            cmbEmpleado.Location = new Point(70, 161);
            cmbEmpleado.Name = "cmbEmpleado";
            cmbEmpleado.Size = new Size(151, 28);
            cmbEmpleado.TabIndex = 1;
            // 
            // cmbVehiculo
            // 
            cmbVehiculo.FormattingEnabled = true;
            cmbVehiculo.Location = new Point(431, 72);
            cmbVehiculo.Name = "cmbVehiculo";
            cmbVehiculo.Size = new Size(151, 28);
            cmbVehiculo.TabIndex = 2;
            // 
            // cmbSucursal
            // 
            cmbSucursal.FormattingEnabled = true;
            cmbSucursal.Location = new Point(431, 161);
            cmbSucursal.Name = "cmbSucursal";
            cmbSucursal.Size = new Size(151, 28);
            cmbSucursal.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 59);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 4;
            label1.Text = "Cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 138);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 5;
            label2.Text = "Empleado";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(431, 49);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 6;
            label3.Text = "Vehículo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(441, 138);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 7;
            label4.Text = "Sucursal";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(70, 237);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(90, 214);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 10;
            label5.Text = "Precio";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(441, 224);
            label6.Name = "label6";
            label6.Size = new Size(120, 20);
            label6.TabIndex = 11;
            label6.Text = "Método de Pago";
            // 
            // cmbPago
            // 
            cmbPago.FormattingEnabled = true;
            cmbPago.Location = new Point(431, 247);
            cmbPago.Name = "cmbPago";
            cmbPago.Size = new Size(151, 28);
            cmbPago.TabIndex = 12;
            cmbPago.SelectedIndexChanged += cmbPago_SelectedIndexChanged;
            // 
            // btnVender
            // 
            btnVender.Location = new Point(275, 329);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(199, 29);
            btnVender.TabIndex = 13;
            btnVender.Text = "Realizar Venta";
            btnVender.UseVisualStyleBackColor = true;
            btnVender.Click += btnVender_Click;
            // 
            // btnFactura
            // 
            btnFactura.Location = new Point(275, 381);
            btnFactura.Name = "btnFactura";
            btnFactura.Size = new Size(199, 29);
            btnFactura.TabIndex = 14;
            btnFactura.Text = "Generar Factura";
            btnFactura.UseVisualStyleBackColor = true;
            btnFactura.Click += btnFactura_Click;
            // 
            // btnAgregarVehiculo
            // 
            btnAgregarVehiculo.Location = new Point(626, 71);
            btnAgregarVehiculo.Name = "btnAgregarVehiculo";
            btnAgregarVehiculo.Size = new Size(94, 29);
            btnAgregarVehiculo.TabIndex = 15;
            btnAgregarVehiculo.Text = "Agregar ";
            btnAgregarVehiculo.UseVisualStyleBackColor = true;
            btnAgregarVehiculo.Click += btnAgregarVehiculo_Click;
            // 
            // dgvDetalle
            // 
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { Vehiculo, VIN, Precio, IdVehiculo });
            dgvDetalle.Location = new Point(612, 115);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.Size = new Size(430, 188);
            dgvDetalle.TabIndex = 16;
            dgvDetalle.CellContentClick += dgvDetalle_CellContentClick;
            // 
            // Vehiculo
            // 
            Vehiculo.HeaderText = "Vehículo";
            Vehiculo.MinimumWidth = 6;
            Vehiculo.Name = "Vehiculo";
            Vehiculo.Width = 125;
            // 
            // VIN
            // 
            VIN.HeaderText = "VIN";
            VIN.MinimumWidth = 6;
            VIN.Name = "VIN";
            VIN.Width = 125;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 6;
            Precio.Name = "Precio";
            Precio.Width = 125;
            // 
            // IdVehiculo
            // 
            IdVehiculo.HeaderText = "IdVehiculo";
            IdVehiculo.MinimumWidth = 6;
            IdVehiculo.Name = "IdVehiculo";
            IdVehiculo.Visible = false;
            IdVehiculo.Width = 125;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(612, 329);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 20);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "Total Bs.";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 38);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 18;
            label7.Text = "Tasa de interés (%)";
            // 
            // txtTasa
            // 
            txtTasa.Location = new Point(138, 38);
            txtTasa.Name = "txtTasa";
            txtTasa.Size = new Size(125, 27);
            txtTasa.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 68);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 21;
            label8.Text = "Plazo ";
            // 
            // nudPlazo
            // 
            nudPlazo.Location = new Point(113, 68);
            nudPlazo.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            nudPlazo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPlazo.Name = "nudPlazo";
            nudPlazo.Size = new Size(150, 27);
            nudPlazo.TabIndex = 22;
            nudPlazo.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // grpCredito
            // 
            grpCredito.Controls.Add(label7);
            grpCredito.Controls.Add(label8);
            grpCredito.Controls.Add(nudPlazo);
            grpCredito.Controls.Add(txtTasa);
            grpCredito.Location = new Point(817, 309);
            grpCredito.Name = "grpCredito";
            grpCredito.Size = new Size(225, 139);
            grpCredito.TabIndex = 23;
            grpCredito.TabStop = false;
            grpCredito.Text = "Datos del Crédito";
            // 
            // FrmVenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1118, 450);
            Controls.Add(lblTotal);
            Controls.Add(grpCredito);
            Controls.Add(dgvDetalle);
            Controls.Add(btnAgregarVehiculo);
            Controls.Add(btnFactura);
            Controls.Add(btnVender);
            Controls.Add(cmbPago);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(txtPrecio);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbSucursal);
            Controls.Add(cmbVehiculo);
            Controls.Add(cmbEmpleado);
            Controls.Add(cmbCliente);
            Name = "FrmVenta";
            Text = "FrmVenta";
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPlazo).EndInit();
            grpCredito.ResumeLayout(false);
            grpCredito.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbCliente;
        private ComboBox cmbEmpleado;
        private ComboBox cmbVehiculo;
        private ComboBox cmbSucursal;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtPrecio;
        private Label label5;
        private Label label6;
        private ComboBox cmbPago;
        private Button btnVender;
        private Button btnFactura;
        private Button btnAgregarVehiculo;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn Vehiculo;
        private DataGridViewTextBoxColumn VIN;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn IdVehiculo;
        private Label lblTotal;
        private Label label7;
        private TextBox txtTasa;
        private Label label8;
        private NumericUpDown nudPlazo;
        private GroupBox grpCredito;
    }
}