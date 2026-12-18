namespace pizzeriaLaToscana
{
    public partial class pizzeriaLaToscana : Form
    {
        public pizzeriaLaToscana()
        {
            InitializeComponent();

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;
            nudCantidad.Value = 1;


            rbPersonal.CheckedChanged += CambiarTamano;
            rbMediana.CheckedChanged += CambiarTamano;
            rbFamiliar.CheckedChanged += CambiarTamano;


            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }
        private void CambiarTamano(object sender, EventArgs e)
        {
            if (rbPersonal.Checked ||
                rbMediana.Checked ||
                rbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
            else
            {
                grpExtras.Enabled = false;
            }
        }




        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void grpTamano_Enter(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" ||
               txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Debe escribir el nombre y el teléfono.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!rbPersonal.Checked &&
                !rbMediana.Checked &&
                !rbFamiliar.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar un tamaño de pizza.",
                    "Falta el tamaño",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            if (!rbLlevar.Checked &&
                !rbDomicilio.Checked &&
                !rbLocal.Checked)
            {
                MessageBox.Show(
                    "Debe seleccionar un tipo de entrega.",
                    "Falta la entrega",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }


            decimal precioTamano = 0;

            if (rbPersonal.Checked)
            {
                precioTamano = 250;
            }
            else if (rbMediana.Checked)
            {
                precioTamano = 450;
            }
            else if (rbFamiliar.Checked)
            {
                precioTamano = 700;
            }


            decimal precioExtras = 0;

            if (chkQueso.Checked)
            {
                precioExtras += 80;
            }

            if (chkPeperoni.Checked)
            {
                precioExtras += 100;
            }

            if (chkVegetales.Checked)
            {
                precioExtras += 60;
            }

            decimal cantidad = nudCantidad.Value;

            decimal subtotal =
                (precioTamano + precioExtras) * cantidad;


            decimal descuento = 0;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * 0.05m;
            }

            decimal recargo = 0;

            if (rbDomicilio.Checked)
            {
                recargo = 150;
            }


            decimal total = subtotal - descuento + recargo;


            lblSubtotal.Text = "RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "RD$ " + recargo.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPeperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            nudCantidad.Value = 1;

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
               "¿Está seguro de que desea salir?",
               "Confirmar salida",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
