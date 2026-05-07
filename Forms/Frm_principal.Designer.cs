namespace ConversorDeMonedas
{
    partial class Frm_principal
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
            btnCalcular = new Button();
            lblMoneda = new Label();
            lblMonto = new Label();
            cmbMoneda = new ComboBox();
            txtMonto = new TextBox();
            gbConversiones = new GroupBox();
            SuspendLayout();
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(278, 86);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(152, 31);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblMoneda
            // 
            lblMoneda.AutoSize = true;
            lblMoneda.Font = new Font("Segoe UI", 10F);
            lblMoneda.Location = new Point(25, 18);
            lblMoneda.Name = "lblMoneda";
            lblMoneda.Size = new Size(73, 23);
            lblMoneda.TabIndex = 1;
            lblMoneda.Text = "Moneda";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10F);
            lblMonto.Location = new Point(278, 19);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(61, 23);
            lblMonto.TabIndex = 1;
            lblMonto.Text = "Monto";
            // 
            // cmbMoneda
            // 
            cmbMoneda.FormattingEnabled = true;
            cmbMoneda.Location = new Point(25, 44);
            cmbMoneda.Name = "cmbMoneda";
            cmbMoneda.Size = new Size(229, 28);
            cmbMoneda.TabIndex = 2;
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(278, 44);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(152, 27);
            txtMonto.TabIndex = 3;
            // 
            // gbConversiones
            // 
            gbConversiones.Location = new Point(12, 138);
            gbConversiones.Name = "gbConversiones";
            gbConversiones.Size = new Size(435, 321);
            gbConversiones.TabIndex = 4;
            gbConversiones.TabStop = false;
            gbConversiones.Text = "Conversiones";
            // 
            // Frm_principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 481);
            Controls.Add(gbConversiones);
            Controls.Add(txtMonto);
            Controls.Add(cmbMoneda);
            Controls.Add(lblMonto);
            Controls.Add(lblMoneda);
            Controls.Add(btnCalcular);
            Name = "Frm_principal";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalcular;
        private Label lblMoneda;
        private Label lblMonto;
        private ComboBox cmbMoneda;
        private TextBox txtMonto;
        private GroupBox gbConversiones;
    }
}
