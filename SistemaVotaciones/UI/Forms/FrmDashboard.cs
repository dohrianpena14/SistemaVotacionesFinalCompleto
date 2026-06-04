using SistemaVotaciones.BLL;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmDashboard : Form
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();
        private PlanchaBLL planchaBLL = new PlanchaBLL();
        private VotoBLL votoBLL = new VotoBLL();

        public FrmDashboard()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            lblUsuarios.Text = usuarioBLL.ContarUsuarios().ToString();
            lblPlanchas.Text = planchaBLL.ContarPlanchas().ToString();
            lblVotos.Text = votoBLL.ContarVotos().ToString();
            lblNulos.Text = votoBLL.ContarNulos().ToString();
        }
    }
}