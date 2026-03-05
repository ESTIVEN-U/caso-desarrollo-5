namespace caso_desarrollo__5
{
    partial class frmContado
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
            label9 = new Label();
            lblFecha = new Label();
            label11 = new Label();
            lblHora = new Label();
            label13 = new Label();
            lblNeto = new Label();
            label15 = new Label();
            txtCliente = new TextBox();
            cboProducto = new ComboBox();
            txtRuc = new TextBox();
            txtCantidad = new TextBox();
            btnAdquirir = new Button();
            lvDetalle = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            lstResumen = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 9F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(287, 21);
            label1.Name = "label1";
            label1.Size = new Size(225, 15);
            label1.TabIndex = 0;
            label1.Text = "VENTA DE PRODUCTOS AL CONTADO ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(51, 57);
            label2.Name = "label2";
            label2.Size = new Size(103, 15);
            label2.TabIndex = 1;
            label2.Text = "DATOS CLIENTE ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 9F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(51, 87);
            label3.Name = "label3";
            label3.Size = new Size(161, 15);
            label3.TabIndex = 2;
            label3.Text = "CLIENTE O RAZON SOCIAL ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 9F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(51, 151);
            label4.Name = "label4";
            label4.Size = new Size(125, 15);
            label4.TabIndex = 3;
            label4.Text = "DATOS DE LA VENTA";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 9F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(51, 198);
            label5.Name = "label5";
            label5.Size = new Size(178, 15);
            label5.TabIndex = 4;
            label5.Text = "SELECCIONE UN PRODUCTO ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(51, 380);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 5;
            label6.Text = "RESUMEN";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 9F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(354, 87);
            label7.Name = "label7";
            label7.Size = new Size(33, 15);
            label7.TabIndex = 6;
            label7.Text = "RUC";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 9F);
            label8.ForeColor = Color.Black;
            label8.Location = new Point(354, 191);
            label8.Name = "label8";
            label8.Size = new Size(137, 15);
            label8.TabIndex = 7;
            label8.Text = "CANTIDAD SOLICITADA";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 9F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(500, 64);
            label9.Name = "label9";
            label9.Size = new Size(46, 15);
            label9.TabIndex = 8;
            label9.Text = "FECHA";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Microsoft Sans Serif", 9F);
            lblFecha.ForeColor = Color.Cyan;
            lblFecha.Location = new Point(500, 87);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 15);
            lblFecha.TabIndex = 9;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 9F);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(614, 64);
            label11.Name = "label11";
            label11.Size = new Size(41, 15);
            label11.TabIndex = 10;
            label11.Text = "HORA";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Microsoft Sans Serif", 9F);
            lblHora.ForeColor = Color.Cyan;
            lblHora.Location = new Point(614, 87);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(0, 15);
            lblHora.TabIndex = 11;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(531, 407);
            label13.Name = "label13";
            label13.Size = new Size(90, 15);
            label13.TabIndex = 12;
            label13.Text = "NETO A PAGAR ";
            label13.Click += label13_Click;
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Location = new Point(556, 434);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(56, 15);
            lblNeto.TabIndex = 13;
            lblNeto.Text = "lblMonto";
            lblNeto.Click += label14_Click;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Microsoft Sans Serif", 9F);
            label15.ForeColor = Color.Cyan;
            label15.Location = new Point(360, 191);
            label15.Name = "label15";
            label15.Size = new Size(0, 15);
            label15.TabIndex = 14;
            // 
            // txtCliente
            // 
            txtCliente.BackColor = Color.White;
            txtCliente.Font = new Font("Microsoft Sans Serif", 9F);
            txtCliente.ForeColor = Color.Cyan;
            txtCliente.Location = new Point(51, 115);
            txtCliente.Margin = new Padding(3, 2, 3, 2);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(222, 21);
            txtCliente.TabIndex = 15;
            // 
            // cboProducto
            // 
            cboProducto.BackColor = Color.White;
            cboProducto.Font = new Font("Microsoft Sans Serif", 9F);
            cboProducto.ForeColor = Color.Cyan;
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(51, 215);
            cboProducto.Margin = new Padding(3, 2, 3, 2);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(203, 23);
            cboProducto.TabIndex = 16;
            // 
            // txtRuc
            // 
            txtRuc.BackColor = Color.White;
            txtRuc.Font = new Font("Microsoft Sans Serif", 9F);
            txtRuc.ForeColor = Color.Cyan;
            txtRuc.Location = new Point(323, 115);
            txtRuc.Margin = new Padding(3, 2, 3, 2);
            txtRuc.Name = "txtRuc";
            txtRuc.Size = new Size(110, 21);
            txtRuc.TabIndex = 17;
            // 
            // txtCantidad
            // 
            txtCantidad.BackColor = Color.White;
            txtCantidad.Font = new Font("Microsoft Sans Serif", 9F);
            txtCantidad.ForeColor = Color.Black;
            txtCantidad.Location = new Point(380, 215);
            txtCantidad.Margin = new Padding(3, 2, 3, 2);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(110, 21);
            txtCantidad.TabIndex = 18;
            // 
            // btnAdquirir
            // 
            btnAdquirir.BackColor = Color.Transparent;
            btnAdquirir.Font = new Font("Microsoft Sans Serif", 9F);
            btnAdquirir.ForeColor = Color.Black;
            btnAdquirir.Location = new Point(511, 123);
            btnAdquirir.Margin = new Padding(3, 2, 3, 2);
            btnAdquirir.Name = "btnAdquirir";
            btnAdquirir.Size = new Size(132, 22);
            btnAdquirir.TabIndex = 19;
            btnAdquirir.Text = "ADQUIRIR";
            btnAdquirir.UseVisualStyleBackColor = false;
            btnAdquirir.Click += btnAdquirir_Click;
            // 
            // lvDetalle
            // 
            lvDetalle.BackColor = Color.White;
            lvDetalle.CheckBoxes = true;
            lvDetalle.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lvDetalle.Font = new Font("Microsoft Sans Serif", 9F);
            lvDetalle.ForeColor = Color.Cyan;
            lvDetalle.Location = new Point(42, 262);
            lvDetalle.Margin = new Padding(3, 2, 3, 2);
            lvDetalle.Name = "lvDetalle";
            lvDetalle.Size = new Size(651, 107);
            lvDetalle.TabIndex = 20;
            lvDetalle.UseCompatibleStateImageBehavior = false;
            lvDetalle.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ITEM";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "DESCRIPCION DE PRODUCTO ";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "CANTIDAD";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 150;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "PRECIO";
            columnHeader4.TextAlign = HorizontalAlignment.Center;
            columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "SUBTOTAL";
            columnHeader5.TextAlign = HorizontalAlignment.Center;
            columnHeader5.Width = 150;
            // 
            // lstResumen
            // 
            lstResumen.BackColor = Color.White;
            lstResumen.ForeColor = Color.White;
            lstResumen.FormattingEnabled = true;
            lstResumen.Location = new Point(42, 389);
            lstResumen.Margin = new Padding(3, 2, 3, 2);
            lstResumen.Name = "lstResumen";
            lstResumen.Size = new Size(391, 244);
            lstResumen.TabIndex = 21;
            // 
            // frmContado
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Blue;
            ClientSize = new Size(731, 562);
            Controls.Add(lstResumen);
            Controls.Add(lvDetalle);
            Controls.Add(btnAdquirir);
            Controls.Add(txtCantidad);
            Controls.Add(txtRuc);
            Controls.Add(cboProducto);
            Controls.Add(txtCliente);
            Controls.Add(label15);
            Controls.Add(lblNeto);
            Controls.Add(label13);
            Controls.Add(lblHora);
            Controls.Add(label11);
            Controls.Add(lblFecha);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.Control;
            Margin = new Padding(3, 2, 3, 2);
            Name = "frmContado";
            Text = "frmContado";
            TransparencyKey = Color.Red;
            Load += frmContado_Load;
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
        private Label label9;
        private Label lblFecha;
        private Label label11;
        private Label lblHora;
        private Label label13;
        private Label lblNeto;
        private Label label15;
        private TextBox txtCliente;
        private ComboBox cboProducto;
        private TextBox txtRuc;
        private TextBox txtCantidad;
        private Button btnAdquirir;
        private ListView lvDetalle;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ListBox lstResumen;
    }
}