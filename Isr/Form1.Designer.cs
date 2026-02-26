namespace Isr
{
    partial class frmIsr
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
            txtSueldo = new TextBox();
            lblSueldo = new Label();
            btnCalcular = new Button();
            SuspendLayout();
            // 
            // txtSueldo
            // 
            txtSueldo.Font = new Font("Arial Narrow", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSueldo.Location = new Point(39, 82);
            txtSueldo.Name = "txtSueldo";
            txtSueldo.Size = new Size(212, 32);
            txtSueldo.TabIndex = 0;
            txtSueldo.TextChanged += txtSueldo_TextChanged;
            // 
            // lblSueldo
            // 
            lblSueldo.AutoSize = true;
            lblSueldo.Font = new Font("Arial Narrow", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSueldo.Location = new Point(39, 37);
            lblSueldo.Name = "lblSueldo";
            lblSueldo.Size = new Size(123, 23);
            lblSueldo.TabIndex = 1;
            lblSueldo.Text = "Sueldo Mensual";
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Arial Narrow", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalcular.Location = new Point(39, 176);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(81, 30);
            btnCalcular.TabIndex = 2;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // frmIsr
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 281);
            Controls.Add(btnCalcular);
            Controls.Add(lblSueldo);
            Controls.Add(txtSueldo);
            Name = "frmIsr";
            Text = "Calculo De ISR Mensual";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSueldo;
        private Label lblSueldo;
        private Button btnCalcular;
    }
}
