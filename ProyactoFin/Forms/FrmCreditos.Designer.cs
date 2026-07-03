namespace ProyactoFin.Forms
{
    partial class FrmCreditos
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
            dgvCreditos = new DataGridView();
            dgvCuotas = new DataGridView();
            btnPagarCuota = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCuotas).BeginInit();
            SuspendLayout();
            // 
            // dgvCreditos
            // 
            dgvCreditos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCreditos.Location = new Point(22, 87);
            dgvCreditos.Name = "dgvCreditos";
            dgvCreditos.RowHeadersWidth = 51;
            dgvCreditos.Size = new Size(742, 121);
            dgvCreditos.TabIndex = 0;
            dgvCreditos.CellContentClick += dgvCreditos_CellClick;
            // 
            // dgvCuotas
            // 
            dgvCuotas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCuotas.Location = new Point(22, 246);
            dgvCuotas.Name = "dgvCuotas";
            dgvCuotas.RowHeadersWidth = 51;
            dgvCuotas.Size = new Size(742, 121);
            dgvCuotas.TabIndex = 1;
            // 
            // btnPagarCuota
            // 
            btnPagarCuota.Location = new Point(217, 385);
            btnPagarCuota.Name = "btnPagarCuota";
            btnPagarCuota.Size = new Size(235, 29);
            btnPagarCuota.TabIndex = 2;
            btnPagarCuota.Text = "Marcar cuota como pagada";
            btnPagarCuota.UseVisualStyleBackColor = true;
            btnPagarCuota.Click += btnPagarCuota_Click;
            // 
            // FrmCreditos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnPagarCuota);
            Controls.Add(dgvCuotas);
            Controls.Add(dgvCreditos);
            Name = "FrmCreditos";
            Text = "FrmCreditos";
            ((System.ComponentModel.ISupportInitialize)dgvCreditos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCuotas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCreditos;
        private DataGridView dgvCuotas;
        private Button btnPagarCuota;
    }
}