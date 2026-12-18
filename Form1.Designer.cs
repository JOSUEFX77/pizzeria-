namespace pizzeriaLaToscana
{
    partial class pizzeriaLaToscana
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
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTituloEncabezado = new Label();
            pnlBotones = new Panel();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnCalcular = new Button();
            pnlResumen = new Panel();
            lblTotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            label1 = new Label();
            lblSubtotal = new Label();
            lblTotalEnc = new Label();
            lblRecargoEnc = new Label();
            lblDescuentoEnc = new Label();
            lblSubtotalEnc = new Label();
            grpCliente = new GroupBox();
            nudCantidad = new NumericUpDown();
            txtTelefono = new TextBox();
            txtNombre = new TextBox();
            lblCantidad = new Label();
            lblTelefono = new Label();
            lblNombre = new Label();
            grpTamano = new GroupBox();
            rbMediana = new RadioButton();
            rbFamiliar = new RadioButton();
            rbPersonal = new RadioButton();
            grpExtras = new GroupBox();
            chkVegetales = new CheckBox();
            chkPeperoni = new CheckBox();
            chkQueso = new CheckBox();
            grpEntregas = new GroupBox();
            rbLocal = new RadioButton();
            rbDomicilio = new RadioButton();
            rbLlevar = new RadioButton();
            pnlEncabezado.SuspendLayout();
            pnlBotones.SuspendLayout();
            pnlResumen.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpTamano.SuspendLayout();
            grpExtras.SuspendLayout();
            grpEntregas.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(192, 0, 0);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTituloEncabezado);
            pnlEncabezado.Location = new Point(12, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(993, 125);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitulo.Location = new Point(445, 66);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(143, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Registro de pedidos";
            // 
            // lblTituloEncabezado
            // 
            lblTituloEncabezado.AutoSize = true;
            lblTituloEncabezado.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTituloEncabezado.ForeColor = SystemColors.ButtonFace;
            lblTituloEncabezado.Location = new Point(349, 25);
            lblTituloEncabezado.Name = "lblTituloEncabezado";
            lblTituloEncabezado.Size = new Size(344, 41);
            lblTituloEncabezado.TabIndex = 0;
            lblTituloEncabezado.Text = "PIZZERIA LA TOSCANA";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(255, 224, 192);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Location = new Point(12, 698);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(993, 69);
            pnlBotones.TabIndex = 1;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSalir.Location = new Point(709, 16);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(212, 35);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiar.Location = new Point(395, 17);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(212, 35);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCalcular.Location = new Point(44, 16);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(212, 35);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.FromArgb(255, 255, 192);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(label1);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTotalEnc);
            pnlResumen.Controls.Add(lblRecargoEnc);
            pnlResumen.Controls.Add(lblDescuentoEnc);
            pnlResumen.Controls.Add(lblSubtotalEnc);
            pnlResumen.ForeColor = Color.FromArgb(255, 255, 192);
            pnlResumen.Location = new Point(12, 500);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(993, 178);
            pnlResumen.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkRed;
            lblTotal.Location = new Point(362, 135);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(118, 32);
            lblTotal.TabIndex = 8;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.ForeColor = Color.Black;
            lblDescuento.Location = new Point(372, 71);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(68, 20);
            lblDescuento.TabIndex = 7;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.ForeColor = Color.Black;
            lblRecargo.Location = new Point(372, 102);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(68, 20);
            lblRecargo.TabIndex = 6;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.Black;
            label1.Location = new Point(372, 135);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 5;
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.ForeColor = Color.Black;
            lblSubtotal.Location = new Point(372, 36);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(68, 20);
            lblSubtotal.TabIndex = 4;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblTotalEnc
            // 
            lblTotalEnc.AutoSize = true;
            lblTotalEnc.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotalEnc.ForeColor = Color.DarkRed;
            lblTotalEnc.Location = new Point(22, 135);
            lblTotalEnc.Name = "lblTotalEnc";
            lblTotalEnc.Size = new Size(204, 32);
            lblTotalEnc.TabIndex = 3;
            lblTotalEnc.Text = "TOTAL A PAGAR:";
            // 
            // lblRecargoEnc
            // 
            lblRecargoEnc.AutoSize = true;
            lblRecargoEnc.ForeColor = Color.Black;
            lblRecargoEnc.Location = new Point(22, 102);
            lblRecargoEnc.Name = "lblRecargoEnc";
            lblRecargoEnc.Size = new Size(67, 20);
            lblRecargoEnc.TabIndex = 2;
            lblRecargoEnc.Text = "Recargo:";
            // 
            // lblDescuentoEnc
            // 
            lblDescuentoEnc.AutoSize = true;
            lblDescuentoEnc.ForeColor = Color.Black;
            lblDescuentoEnc.Location = new Point(22, 71);
            lblDescuentoEnc.Name = "lblDescuentoEnc";
            lblDescuentoEnc.Size = new Size(82, 20);
            lblDescuentoEnc.TabIndex = 1;
            lblDescuentoEnc.Text = "Descuento:";
            // 
            // lblSubtotalEnc
            // 
            lblSubtotalEnc.AutoSize = true;
            lblSubtotalEnc.ForeColor = Color.Black;
            lblSubtotalEnc.Location = new Point(22, 36);
            lblSubtotalEnc.Name = "lblSubtotalEnc";
            lblSubtotalEnc.Size = new Size(68, 20);
            lblSubtotalEnc.TabIndex = 0;
            lblSubtotalEnc.Text = "Subtotal:";
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(nudCantidad);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblCantidad);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpCliente.ForeColor = Color.Maroon;
            grpCliente.Location = new Point(12, 145);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(993, 125);
            grpCliente.TabIndex = 3;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del pedido";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(596, 71);
            nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(153, 27);
            nudCantidad.TabIndex = 5;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(99, 71);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(368, 27);
            txtTelefono.TabIndex = 4;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(163, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(797, 27);
            txtNombre.TabIndex = 3;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F);
            lblCantidad.ForeColor = Color.Black;
            lblCantidad.Location = new Point(518, 74);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(72, 20);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 9F);
            lblTelefono.ForeColor = Color.Black;
            lblTelefono.Location = new Point(23, 74);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 1;
            lblTelefono.Text = "Telefono:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F);
            lblNombre.ForeColor = Color.Black;
            lblNombre.Location = new Point(23, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(135, 20);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // grpTamano
            // 
            grpTamano.Controls.Add(rbMediana);
            grpTamano.Controls.Add(rbFamiliar);
            grpTamano.Controls.Add(rbPersonal);
            grpTamano.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpTamano.ForeColor = Color.Maroon;
            grpTamano.Location = new Point(12, 287);
            grpTamano.Name = "grpTamano";
            grpTamano.Size = new Size(310, 196);
            grpTamano.TabIndex = 4;
            grpTamano.TabStop = false;
            grpTamano.Text = "Tamaño";
            grpTamano.Enter += grpTamano_Enter;
            // 
            // rbMediana
            // 
            rbMediana.AutoSize = true;
            rbMediana.Font = new Font("Segoe UI", 9F);
            rbMediana.ForeColor = Color.Black;
            rbMediana.Location = new Point(23, 94);
            rbMediana.Name = "rbMediana";
            rbMediana.Size = new Size(88, 24);
            rbMediana.TabIndex = 2;
            rbMediana.TabStop = true;
            rbMediana.Text = "Mediana";
            rbMediana.UseVisualStyleBackColor = true;
            // 
            // rbFamiliar
            // 
            rbFamiliar.AutoSize = true;
            rbFamiliar.Font = new Font("Segoe UI", 9F);
            rbFamiliar.ForeColor = Color.Black;
            rbFamiliar.Location = new Point(23, 137);
            rbFamiliar.Name = "rbFamiliar";
            rbFamiliar.Size = new Size(82, 24);
            rbFamiliar.TabIndex = 1;
            rbFamiliar.TabStop = true;
            rbFamiliar.Text = "Familiar";
            rbFamiliar.UseVisualStyleBackColor = true;
            // 
            // rbPersonal
            // 
            rbPersonal.AutoSize = true;
            rbPersonal.Font = new Font("Segoe UI", 9F);
            rbPersonal.ForeColor = Color.Black;
            rbPersonal.Location = new Point(23, 52);
            rbPersonal.Name = "rbPersonal";
            rbPersonal.Size = new Size(85, 24);
            rbPersonal.TabIndex = 0;
            rbPersonal.TabStop = true;
            rbPersonal.Text = "Personal";
            rbPersonal.UseVisualStyleBackColor = true;
            // 
            // grpExtras
            // 
            grpExtras.Controls.Add(chkVegetales);
            grpExtras.Controls.Add(chkPeperoni);
            grpExtras.Controls.Add(chkQueso);
            grpExtras.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpExtras.ForeColor = Color.Maroon;
            grpExtras.Location = new Point(338, 287);
            grpExtras.Name = "grpExtras";
            grpExtras.Size = new Size(322, 196);
            grpExtras.TabIndex = 5;
            grpExtras.TabStop = false;
            grpExtras.Text = "Extras";
            // 
            // chkVegetales
            // 
            chkVegetales.AutoSize = true;
            chkVegetales.Font = new Font("Segoe UI", 9F);
            chkVegetales.ForeColor = Color.Black;
            chkVegetales.Location = new Point(23, 137);
            chkVegetales.Name = "chkVegetales";
            chkVegetales.Size = new Size(132, 24);
            chkVegetales.TabIndex = 2;
            chkVegetales.Text = "Vegetales extra";
            chkVegetales.UseVisualStyleBackColor = true;
            // 
            // chkPeperoni
            // 
            chkPeperoni.AutoSize = true;
            chkPeperoni.Font = new Font("Segoe UI", 9F);
            chkPeperoni.ForeColor = Color.Black;
            chkPeperoni.Location = new Point(23, 95);
            chkPeperoni.Name = "chkPeperoni";
            chkPeperoni.Size = new Size(126, 24);
            chkPeperoni.TabIndex = 1;
            chkPeperoni.Text = "Peperoni extra";
            chkPeperoni.UseVisualStyleBackColor = true;
            chkPeperoni.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // chkQueso
            // 
            chkQueso.AutoSize = true;
            chkQueso.Font = new Font("Segoe UI", 9F);
            chkQueso.ForeColor = Color.Black;
            chkQueso.Location = new Point(23, 52);
            chkQueso.Name = "chkQueso";
            chkQueso.Size = new Size(110, 24);
            chkQueso.TabIndex = 0;
            chkQueso.Text = "Queso extra";
            chkQueso.UseVisualStyleBackColor = true;
            // 
            // grpEntregas
            // 
            grpEntregas.Controls.Add(rbLocal);
            grpEntregas.Controls.Add(rbDomicilio);
            grpEntregas.Controls.Add(rbLlevar);
            grpEntregas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpEntregas.ForeColor = Color.Maroon;
            grpEntregas.Location = new Point(679, 287);
            grpEntregas.Name = "grpEntregas";
            grpEntregas.Size = new Size(326, 196);
            grpEntregas.TabIndex = 6;
            grpEntregas.TabStop = false;
            grpEntregas.Text = "Entregas";
            // 
            // rbLocal
            // 
            rbLocal.AutoSize = true;
            rbLocal.Font = new Font("Segoe UI", 9F);
            rbLocal.ForeColor = Color.Black;
            rbLocal.Location = new Point(17, 137);
            rbLocal.Name = "rbLocal";
            rbLocal.Size = new Size(98, 24);
            rbLocal.TabIndex = 3;
            rbLocal.TabStop = true;
            rbLocal.Text = "En el local";
            rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            rbDomicilio.AutoSize = true;
            rbDomicilio.Font = new Font("Segoe UI", 9F);
            rbDomicilio.ForeColor = Color.Black;
            rbDomicilio.Location = new Point(17, 94);
            rbDomicilio.Name = "rbDomicilio";
            rbDomicilio.Size = new Size(107, 24);
            rbDomicilio.TabIndex = 4;
            rbDomicilio.TabStop = true;
            rbDomicilio.Text = "A domicilio";
            rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            rbLlevar.AutoSize = true;
            rbLlevar.Font = new Font("Segoe UI", 9F);
            rbLlevar.ForeColor = Color.Black;
            rbLlevar.Location = new Point(17, 52);
            rbLlevar.Name = "rbLlevar";
            rbLlevar.Size = new Size(98, 24);
            rbLlevar.TabIndex = 5;
            rbLlevar.TabStop = true;
            rbLlevar.Text = "Para llevar";
            rbLlevar.UseVisualStyleBackColor = true;
            // 
            // pizzeriaLaToscana
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1017, 779);
            Controls.Add(grpEntregas);
            Controls.Add(grpExtras);
            Controls.Add(grpTamano);
            Controls.Add(grpCliente);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Controls.Add(pnlEncabezado);
            Name = "pizzeriaLaToscana";
            Text = "La Toscana - Pedidos";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlBotones.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpTamano.ResumeLayout(false);
            grpTamano.PerformLayout();
            grpExtras.ResumeLayout(false);
            grpExtras.PerformLayout();
            grpEntregas.ResumeLayout(false);
            grpEntregas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Panel pnlBotones;
        private Panel pnlResumen;
        private GroupBox grpCliente;
        private GroupBox grpTamano;
        private GroupBox grpExtras;
        private GroupBox grpEntregas;
        private Label lblSubtitulo;
        private Label lblTituloEncabezado;
        private TextBox txtNombre;
        private Label lblCantidad;
        private Label lblTelefono;
        private Label lblNombre;
        private TextBox txtTelefono;
        private NumericUpDown nudCantidad;
        private RadioButton rbMediana;
        private RadioButton rbFamiliar;
        private RadioButton rbPersonal;
        private RadioButton rbLocal;
        private RadioButton rbDomicilio;
        private RadioButton rbLlevar;
        private CheckBox chkPeperoni;
        private CheckBox chkQueso;
        private CheckBox chkVegetales;
        private Label lblRecargoEnc;
        private Label lblDescuentoEnc;
        private Label lblSubtotalEnc;
        private Label lblTotalEnc;
        private Label lblTotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label label1;
        private Label lblSubtotal;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnCalcular;
    }
}
