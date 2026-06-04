using SistemaVotaciones.BLL;
using SistemaVotaciones.Models;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmUsuarios : Form
    {
        private UsuarioBLL usuarioBLL = new UsuarioBLL();

        public FrmUsuarios()
        {
            InitializeComponent();
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = usuarioBLL.ObtenerTodos();

            if (dgvUsuarios.Columns["Password"] != null)
                dgvUsuarios.Columns["Password"].Visible = false;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" ||
                txtMatricula.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Completa nombre, matrícula y contraseña.");
                return;
            }

            Usuario usuario = new Usuario
            {
                NombreCompleto = txtNombre.Text.Trim(),
                Matricula = txtMatricula.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                Curso = txtCurso.Text.Trim(),
                Seccion = txtSeccion.Text.Trim(),
                Padron = txtPadron.Text.Trim(),
                Rol = cbRol.Text,
                YaVoto = false
            };

            usuarioBLL.Registrar(usuario);

            MessageBox.Show("Usuario registrado correctamente.");

            Limpiar();
            CargarUsuarios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un usuario.");
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["UsuarioId"].Value);

            DialogResult r = MessageBox.Show(
                "¿Seguro que deseas eliminar este usuario?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.Yes)
            {
                usuarioBLL.Eliminar(id);
                CargarUsuarios();
            }
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtMatricula.Clear();
            txtPassword.Clear();
            txtCurso.Clear();
            txtSeccion.Clear();
            txtPadron.Clear();
            cbRol.SelectedIndex = 0;
        }
    }
}