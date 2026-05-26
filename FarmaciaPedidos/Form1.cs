namespace FarmaciaPedidos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbTipo.Items.Add("Analgésico");
            cmbTipo.Items.Add("Analéptico");
            cmbTipo.Items.Add("Anestésico");
            cmbTipo.Items.Add("Antiácido");
            cmbTipo.Items.Add("Antidepresivo");
            cmbTipo.Items.Add("Antibióticos");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void rbEmpsephar_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void rbCofarma_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            txtMedicamento.Clear();
            txtCantidad.Clear();

            cmbTipo.SelectedIndex = -1;

            rbCofarma.Checked = false;
            rbEmpsephar.Checked = false;
            rbCemefar.Checked = false;

            chkPrincipal.Checked = false;
            chkSecundaria.Checked = false;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMedicamento.Text))
            {
                MessageBox.Show(
                    "Ingrese el nombre del medicamento",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (cmbTipo.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Seleccione un tipo de medicamento",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            int cantidad;

            if (!int.TryParse(txtCantidad.Text, out cantidad) || cantidad <= 0)
            {
                MessageBox.Show(
                    "Ingrese una cantidad válida",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!rbCofarma.Checked &&
                !rbEmpsephar.Checked &&
                !rbCemefar.Checked)
            {
                MessageBox.Show(
                    "Seleccione un distribuidor",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!chkPrincipal.Checked &&
                !chkSecundaria.Checked)
            {
                MessageBox.Show(
                    "Seleccione una sucursal",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            string distribuidor = "";

            if (rbCofarma.Checked)
                distribuidor = "Cofarma";

            if (rbEmpsephar.Checked)
                distribuidor = "Empsephar";

            if (rbCemefar.Checked)
                distribuidor = "Cemefar";


            string direccion = "";

            if (chkPrincipal.Checked)
            {
                direccion += "Calle de la Rosa n.28";
            }

            if (chkSecundaria.Checked)
            {
                if (direccion != "")
                    direccion += " y ";

                direccion += "Calle Alcazabilla n.3";
            }

                ResumenPedido frm = new ResumenPedido(
            distribuidor,
            txtMedicamento.Text,
            cmbTipo.Text,
            cantidad,
            direccion);

            frm.ShowDialog();


        }
    }
}
