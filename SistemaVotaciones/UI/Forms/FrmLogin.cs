using SistemaVotaciones.BLL;
using SistemaVotaciones.Models;
using SistemaVotaciones.Utils;
using SistemaVotaciones.UI.Forms;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmLogin : Form
    {
        UsuarioBLL bll = new UsuarioBLL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Usuario usuario = bll.Login(
                txtMatricula.Text,
                txtPassword.Text
            );

            if (usuario == null)
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos"
                );

                return;
            }

            Sesion.UsuarioActual = usuario;

            FrmMenuAdmin frm = new FrmMenuAdmin();

            frm.Show();

            this.Hide();
        }
    }
}