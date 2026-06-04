using SistemaVotaciones.Utils;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmMenuAdmin : Form
    {
        public FrmMenuAdmin()
        {
            InitializeComponent();

            if (Sesion.UsuarioActual != null)
            {
                lblBienvenido.Text = "Bienvenido: " + Sesion.UsuarioActual.NombreCompleto;
                lblRol.Text = "Rol: " + Sesion.UsuarioActual.Rol;
            }
            else
            {
                lblBienvenido.Text = "Bienvenido: Invitado";
                lblRol.Text = "Rol: Sin sesión";
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            new FrmDashboard().ShowDialog();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            new FrmUsuarios().ShowDialog();
        }

        private void btnPlanchas_Click(object sender, EventArgs e)
        {
            new FrmPlanchas().ShowDialog();
        }

        private void btnVotacion_Click(object sender, EventArgs e)
        {
            new FrmVotacion().ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            new FrmReportes().ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Sesion.UsuarioActual = null;
            new FrmLogin().Show();
            this.Hide();
        }
    }
}