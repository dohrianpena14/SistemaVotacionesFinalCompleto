using SistemaVotaciones.BLL;
using SistemaVotaciones.Models;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmPlanchas : Form
    {
        private PlanchaBLL planchaBLL = new PlanchaBLL();

        public FrmPlanchas()
        {
            InitializeComponent();
            CargarPlanchas();
        }

        private void CargarPlanchas()
        {
            dgvPlanchas.DataSource = null;
            dgvPlanchas.DataSource = planchaBLL.ObtenerTodas();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre de la plancha.");
                return;
            }

            Plancha plancha = new Plancha
            {
                Nombre = txtNombre.Text.Trim(),
                Votos = 0
            };

            planchaBLL.Registrar(plancha);

            MessageBox.Show("Plancha registrada correctamente.");

            txtNombre.Clear();
            CargarPlanchas();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPlanchas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una plancha.");
                return;
            }

            int id = Convert.ToInt32(dgvPlanchas.CurrentRow.Cells["PlanchaId"].Value);

            DialogResult r = MessageBox.Show(
                "¿Seguro que deseas eliminar esta plancha?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.Yes)
            {
                planchaBLL.Eliminar(id);
                CargarPlanchas();
            }
        }
    }
}