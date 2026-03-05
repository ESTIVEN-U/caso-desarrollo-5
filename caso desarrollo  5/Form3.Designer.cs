namespace caso_desarrollo__5
{
    partial class frmCredito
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblFecha = new Label();
            label10 = new Label();
            lblHora = new Label();
            lblMonto = new Label();
            lblNeto = new Label();
            txtCliente = new TextBox();
            cboProducto = new ComboBox();
            txtCantidad = new TextBox();
            cboLetras = new ComboBox();
            txtRuc = new TextBox();
            btnAdquirir = new Button();
            lvDetalle = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            label9 = new Label();
            btnMostrar = new Button();
            lvResumen = new ListView();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.ForeColor = Color.SpringGreen;
            label1.Location = new Point(44, 20);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 0;
            label1.Text = "DATOS DEL CLIENTE\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.ForeColor = Color.SpringGreen;
            label2.Location = new Point(44, 49);
            label2.Name = "label2";
            label2.Size = new Size(137, 15);
            label2.TabIndex = 1;
            label2.Text = "CLIENTE RAZON SOCIAL";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.ForeColor = Color.SpringGreen;
            label3.Location = new Point(44, 110);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 2;
            label3.Text = "DATOS DE LA VENTA";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.ForeColor = Color.SpringGreen;
            label4.Location = new Point(44, 134);
            label4.Name = "label4";
            label4.Size = new Size(158, 15);
            label4.TabIndex = 3;
            label4.Text = "SELECCIONE UN PRODUCTO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.ForeColor = Color.SpringGreen;
            label5.Location = new Point(38, 312);
            label5.Name = "label5";
            label5.Size = new Size(139, 30);
            label5.TabIndex = 4;
            label5.Text = "OPCIONES DEL CREDITO \r\n\r\n";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Black;
            label6.ForeColor = Color.SpringGreen;
            label6.Location = new Point(450, 46);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 5;
            label6.Text = "RUC";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Black;
            label7.ForeColor = Color.SpringGreen;
            label7.Location = new Point(335, 134);
            label7.Name = "label7";
            label7.Size = new Size(132, 15);
            label7.TabIndex = 6;
            label7.Text = "CANTIDAD SOLICITADA\r\n";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Black;
            label8.ForeColor = Color.SpringGreen;
            label8.Location = new Point(615, 20);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 7;
            label8.Text = "FECHA";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.BackColor = Color.Black;
            lblFecha.ForeColor = Color.SpringGreen;
            lblFecha.Location = new Point(619, 66);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 8;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Black;
            label10.ForeColor = Color.SpringGreen;
            label10.Location = new Point(712, 20);
            label10.Name = "label10";
            label10.Size = new Size(40, 15);
            label10.TabIndex = 9;
            label10.Text = "HORA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.BackColor = Color.Black;
            lblHora.ForeColor = Color.SpringGreen;
            lblHora.Location = new Point(712, 66);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(0, 15);
            lblHora.TabIndex = 10;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.BackColor = Color.Black;
            lblMonto.ForeColor = Color.SpringGreen;
            lblMonto.Location = new Point(683, 337);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(101, 15);
            lblMonto.TabIndex = 11;
            lblMonto.Text = "MONTO A PAGAR";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.BackColor = Color.Black;
            lblNeto.ForeColor = Color.SpringGreen;
            lblNeto.Location = new Point(683, 375);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(87, 15);
            lblNeto.TabIndex = 12;
            lblNeto.Text = "NETO A PAGAR\r\n";
            // 
            // txtCliente
            // 
            txtCliente.BackColor = Color.Black;
            txtCliente.ForeColor = Color.SpringGreen;
            txtCliente.Location = new Point(44, 66);
            txtCliente.Margin = new Padding(3, 2, 3, 2);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(254, 23);
            txtCliente.TabIndex = 13;
            // 
            // cboProducto
            // 
            cboProducto.BackColor = Color.Black;
            cboProducto.ForeColor = Color.SpringGreen;
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(44, 163);
            cboProducto.Margin = new Padding(3, 2, 3, 2);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(217, 23);
            cboProducto.TabIndex = 14;
            // 
            // txtCantidad
            // 
            txtCantidad.BackColor = Color.Black;
            txtCantidad.ForeColor = Color.SpringGreen;
            txtCantidad.Location = new Point(353, 164);
            txtCantidad.Margin = new Padding(3, 2, 3, 2);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(110, 23);
            txtCantidad.TabIndex = 15;
            // 
            // cboLetras
            // 
            cboLetras.BackColor = Color.Black;
            cboLetras.ForeColor = Color.SpringGreen;
            cboLetras.FormattingEnabled = true;
            cboLetras.Location = new Point(38, 354);
            cboLetras.Margin = new Padding(3, 2, 3, 2);
            cboLetras.Name = "cboLetras";
            cboLetras.Size = new Size(133, 23);
            cboLetras.TabIndex = 16;
            // 
            // txtRuc
            // 
            txtRuc.BackColor = Color.Black;
            txtRuc.ForeColor = Color.SpringGreen;
            txtRuc.Location = new Point(396, 64);
            txtRuc.Margin = new Padding(3, 2, 3, 2);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(127, 23);
            txtRuc.TabIndex = 17;
            // 
            // btnAdquirir
            // 
            btnAdquirir.BackColor = Color.Black;
            btnAdquirir.ForeColor = Color.SpringGreen;
            btnAdquirir.Location = new Point(636, 164);
            btnAdquirir.Margin = new Padding(3, 2, 3, 2);
            btnAdquirir.Name = "btnAdquirir";
            btnAdquirir.Size = new Size(112, 22);
            btnAdquirir.TabIndex = 18;
            btnAdquirir.Text = "ADQUIRIR";
            btnAdquirir.UseVisualStyleBackColor = false;
            btnAdquirir.Click += btnAdquirir_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.BackColor = Color.WhiteSmoke;
            lvDetalle.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvDetalle.ForeColor = Color.SpringGreen;
            lvDetalle.Location = new Point(95, 206);
            lvDetalle.Margin = new Padding(3, 2, 3, 2);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(544, 92);
            lvDetalle.TabIndex = 19;
            lvDetalle.UseCompatibleStateImageBehavior = false;
            lvDetalle.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ITEM";
            columnHeader1.Width = 50;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "DESCRIPCION DEL PRODUCTO";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 250;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "CANTIDAD";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "PRECIO";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SUBTOTAL";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 150;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Black;
            label9.ForeColor = Color.SpringGreen;
            label9.Location = new Point(38, 337);
            label9.Name = "label9";
            label9.Size = new Size(97, 15);
            label9.TabIndex = 20;
            label9.Text = "seleccionar letras";
            // 
            // btnMostrar
            // 
            btnMostrar.BackColor = Color.Black;
            btnMostrar.ForeColor = Color.SpringGreen;
            btnMostrar.Location = new Point(28, 391);
            btnMostrar.Margin = new Padding(3, 2, 3, 2);
            btnMostrar.Name = "btnMostrar";
            btnMostrar.Size = new Size(164, 22);
            btnMostrar.TabIndex = 21;
            btnMostrar.Text = "MOSTRAR RESUMEN";
            btnMostrar.UseVisualStyleBackColor = false;
            btnMostrar.Click += btnMostrar_Click;
            // 
            // lvResumen
            // 
            lvResumen.BackColor = Color.WhiteSmoke;
            lvResumen.Columns.AddRange(new ColumnHeader[] { columnHeader6, columnHeader7 });
            lvResumen.ForeColor = Color.SpringGreen;
            lvResumen.Location = new Point(206, 322);
            lvResumen.Margin = new Padding(3, 2, 3, 2);
            lvResumen.Name = "lvResumen";
            lvResumen.Size = new Size(433, 92);
            lvResumen.TabIndex = 22;
            lvResumen.UseCompatibleStateImageBehavior = false;
            lvResumen.View = View.Details;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "N° Letra";
            columnHeader6.Width = 250;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "Monto";
            columnHeader7.TextAlign = HorizontalAlignment.Center;
            // 
            // frmCredito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 0, 192);
            ClientSize = new Size(838, 437);
            Controls.Add(lvResumen);
            Controls.Add(btnMostrar);
            Controls.Add(label9);
            Controls.Add(lvDetalle);
            Controls.Add(btnAdquirir);
            Controls.Add(txtRuc);
            Controls.Add(cboLetras);
            Controls.Add(txtCantidad);
            Controls.Add(cboProducto);
            Controls.Add(txtCliente);
            Controls.Add(lblNeto);
            Controls.Add(lblMonto);
            Controls.Add(lblHora);
            Controls.Add(label10);
            Controls.Add(lblFecha);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmCredito";
            Text = "Form3";
            Load += frmCredito_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblFecha;
        private Label label10;
        private Label lblHora;
        private Label lblMonto;
        private Label lblNeto;
        private TextBox txtCliente;
        private ComboBox cboProducto;
        private TextBox txtCantidad;
        private ComboBox cboLetras;
        private TextBox txtRuc;
        private Button btnAdquirir;
        private ListView lvDetalle;
        private Label label9;
        private Button btnMostrar;
        private ListView lvResumen;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
    }
}