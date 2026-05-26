using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FarmaciaPedidos
{
    public partial class ResumenPedido : Form
    {
        public ResumenPedido(
            string distribuidor,
            string medicamento,
            string tipo,
            int cantidad,
            string direccion)
        {
            InitializeComponent();

            this.Text = "Pedido al distribuidor " + distribuidor;

            lblResumen.Text =
                cantidad + " unidades del " +
                tipo + " " +
                medicamento;

            lblDireccion.Text =
                "Para la farmacia situada en " +
                direccion;


        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
             "Pedido enviado",
             "Confirmación",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information);
        }
    }
}
