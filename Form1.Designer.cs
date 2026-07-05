namespace GestionClientes
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtIdOrigen = new TextBox();
            txtIdDestino = new TextBox();
            txtMonto = new TextBox();
            txtIdEliminar = new TextBox();
            btnTransferir = new Button();
            btnEliminar = new Button();
            btnRecargar = new Button();
            dgvClientes = new DataGridView();
            txtLog = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // txtIdOrigen
            // 
            txtIdOrigen.Location = new Point(12, 262);
            txtIdOrigen.Name = "txtIdOrigen";
            txtIdOrigen.Size = new Size(100, 23);
            txtIdOrigen.TabIndex = 0;
            txtIdOrigen.TextChanged += txtIdOrigen_TextChanged;
            // 
            // txtIdDestino
            // 
            txtIdDestino.Location = new Point(118, 262);
            txtIdDestino.Name = "txtIdDestino";
            txtIdDestino.Size = new Size(100, 23);
            txtIdDestino.TabIndex = 1;
            txtIdDestino.TextChanged += txtIdDestino_TextChanged;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(224, 262);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(100, 23);
            txtMonto.TabIndex = 2;
            txtMonto.TextChanged += txtMonto_TextChanged;
            // 
            // txtIdEliminar
            // 
            txtIdEliminar.Location = new Point(330, 262);
            txtIdEliminar.Name = "txtIdEliminar";
            txtIdEliminar.Size = new Size(100, 23);
            txtIdEliminar.TabIndex = 3;
            txtIdEliminar.TextChanged += txtIdEliminar_TextChanged;
            // 
            // btnTransferir
            // 
            btnTransferir.Location = new Point(12, 320);
            btnTransferir.Name = "btnTransferir";
            btnTransferir.Size = new Size(75, 23);
            btnTransferir.TabIndex = 4;
            btnTransferir.Text = "Transferir";
            btnTransferir.UseVisualStyleBackColor = true;
            btnTransferir.Click += btnTransferir_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(118, 320);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnRecargar
            // 
            btnRecargar.Location = new Point(224, 320);
            btnRecargar.Name = "btnRecargar";
            btnRecargar.Size = new Size(75, 23);
            btnRecargar.TabIndex = 6;
            btnRecargar.Text = "Recargar";
            btnRecargar.UseVisualStyleBackColor = true;
            btnRecargar.Click += btnRecargar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Dock = DockStyle.Top;
            dgvClientes.Location = new Point(0, 0);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new Size(800, 227);
            dgvClientes.TabIndex = 7;
            dgvClientes.CellContentClick += dgvClientes_CellContentClick;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(436, 262);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(100, 23);
            txtLog.TabIndex = 8;
            txtLog.TextChanged += txtLog_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 244);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 9;
            label1.Text = "IdOrigen";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(118, 244);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 10;
            label2.Text = "IdDestino";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(224, 244);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 11;
            label3.Text = "Monto";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(330, 244);
            label4.Name = "label4";
            label4.Size = new Size(60, 15);
            label4.TabIndex = 12;
            label4.Text = "IdEliminar";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtLog);
            Controls.Add(dgvClientes);
            Controls.Add(btnRecargar);
            Controls.Add(btnEliminar);
            Controls.Add(btnTransferir);
            Controls.Add(txtIdEliminar);
            Controls.Add(txtMonto);
            Controls.Add(txtIdDestino);
            Controls.Add(txtIdOrigen);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }


        #endregion

        private TextBox txtIdOrigen;
        private TextBox txtIdDestino;
        private TextBox txtMonto;
        private TextBox txtIdEliminar;
        private Button btnTransferir;
        private Button btnEliminar;
        private Button btnRecargar;
        private DataGridView dgvClientes;
        private TextBox txtLog;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
