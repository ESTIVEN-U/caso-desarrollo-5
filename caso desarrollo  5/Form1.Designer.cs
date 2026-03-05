namespace caso_desarrollo__5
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
            btnCredito = new Button();
            btnContado = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnCredito
            // 
            btnCredito.BackColor = Color.Cyan;
            btnCredito.Font = new Font("Showcard Gothic", 9F);
            btnCredito.Location = new Point(74, 104);
            btnCredito.Name = "btnCredito";
            btnCredito.Size = new Size(166, 40);
            btnCredito.TabIndex = 0;
            btnCredito.Text = "VENTA AL CREDITO ";
            btnCredito.UseVisualStyleBackColor = false;
            btnCredito.Click += btnCredito_Click;
            // 
            // btnContado
            // 
            btnContado.BackColor = Color.Cyan;
            btnContado.Font = new Font("Showcard Gothic", 9F);
            btnContado.Location = new Point(303, 104);
            btnContado.Name = "btnContado";
            btnContado.Size = new Size(166, 40);
            btnContado.TabIndex = 1;
            btnContado.Text = "VENTA AL CONTADO ";
            btnContado.UseVisualStyleBackColor = false;
            btnContado.Click += btnContado_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Showcard Gothic", 9F);
            label1.ForeColor = Color.Cyan;
            label1.Location = new Point(192, 37);
            label1.Name = "label1";
            label1.Size = new Size(174, 18);
            label1.TabIndex = 2;
            label1.Text = "VENTA DE PRODUCTOS ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(566, 232);
            Controls.Add(label1);
            Controls.Add(btnContado);
            Controls.Add(btnCredito);
            Name = "Form1";
            Text = "Formulario Principal ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCredito;
        private Button btnContado;
        private Label label1;
    }
}
