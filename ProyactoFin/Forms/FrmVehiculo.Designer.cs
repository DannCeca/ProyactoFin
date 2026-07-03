namespace ProyactoFin.Forms
{
    partial class FrmVehiculo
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
            txtVIN = new TextBox();
            lblVIN = new Label();
            lblPlaca = new Label();
            txtPlaca = new TextBox();
            lblColor = new Label();
            txtColor = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvVehiculos = new DataGridView();
            cmbModelo = new ComboBox();
            cmbAlmacen = new ComboBox();
            cmbEstado = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).BeginInit();
            SuspendLayout();
            // 
            // txtVIN
            // 
            txtVIN.Location = new Point(198, 39);
            txtVIN.Name = "txtVIN";
            txtVIN.Size = new Size(125, 27);
            txtVIN.TabIndex = 0;
            // 
            // lblVIN
            // 
            lblVIN.AutoSize = true;
            lblVIN.Location = new Point(85, 42);
            lblVIN.Name = "lblVIN";
            lblVIN.Size = new Size(33, 20);
            lblVIN.TabIndex = 1;
            lblVIN.Text = "VIN";
            // 
            // lblPlaca
            // 
            lblPlaca.AutoSize = true;
            lblPlaca.Location = new Point(85, 97);
            lblPlaca.Name = "lblPlaca";
            lblPlaca.Size = new Size(44, 20);
            lblPlaca.TabIndex = 3;
            lblPlaca.Text = "Placa";
            // 
            // txtPlaca
            // 
            txtPlaca.Location = new Point(198, 94);
            txtPlaca.Name = "txtPlaca";
            txtPlaca.Size = new Size(125, 27);
            txtPlaca.TabIndex = 2;
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(85, 147);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(45, 20);
            lblColor.TabIndex = 5;
            lblColor.Text = "Color";
            // 
            // txtColor
            // 
            txtColor.Location = new Point(198, 144);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(125, 27);
            txtColor.TabIndex = 4;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(85, 200);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(50, 20);
            lblPrecio.TabIndex = 7;
            lblPrecio.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(198, 197);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(125, 27);
            txtPrecio.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(448, 45);
            label5.Name = "label5";
            label5.Size = new Size(61, 20);
            label5.TabIndex = 9;
            label5.Text = "Modelo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(448, 100);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 11;
            label6.Text = "Almacen";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(448, 150);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 13;
            label7.Text = "Estado";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(247, 245);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "button1";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(435, 245);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 15;
            btnEliminar.Text = "button2";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // dgvVehiculos
            // 
            dgvVehiculos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehiculos.Location = new Point(71, 294);
            dgvVehiculos.Name = "dgvVehiculos";
            dgvVehiculos.RowHeadersWidth = 51;
            dgvVehiculos.Size = new Size(628, 188);
            dgvVehiculos.TabIndex = 16;
            // 
            // cmbModelo
            // 
            cmbModelo.FormattingEnabled = true;
            cmbModelo.Location = new Point(552, 47);
            cmbModelo.Name = "cmbModelo";
            cmbModelo.Size = new Size(151, 28);
            cmbModelo.TabIndex = 17;
            // 
            // cmbAlmacen
            // 
            cmbAlmacen.FormattingEnabled = true;
            cmbAlmacen.Location = new Point(552, 100);
            cmbAlmacen.Name = "cmbAlmacen";
            cmbAlmacen.Size = new Size(151, 28);
            cmbAlmacen.TabIndex = 18;
            // 
            // cmbEstado
            // 
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(548, 150);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(151, 28);
            cmbEstado.TabIndex = 19;
            // 
            // FrmVehiculo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbEstado);
            Controls.Add(cmbAlmacen);
            Controls.Add(cmbModelo);
            Controls.Add(dgvVehiculos);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(lblPrecio);
            Controls.Add(txtPrecio);
            Controls.Add(lblColor);
            Controls.Add(txtColor);
            Controls.Add(lblPlaca);
            Controls.Add(txtPlaca);
            Controls.Add(lblVIN);
            Controls.Add(txtVIN);
            Name = "FrmVehiculo";
            Text = "FrmVehiculo";
            Load += FrmVehiculo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVehiculos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVIN;
        private Label lblVIN;
        private Label lblPlaca;
        private TextBox txtPlaca;
        private Label lblColor;
        private TextBox txtColor;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnGuardar;
        private Button btnEliminar;
        private DataGridView dgvVehiculos;
        private ComboBox cmbModelo;
        private ComboBox cmbAlmacen;
        private ComboBox cmbEstado;
    }
}