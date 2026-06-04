namespace SistemaVotaciones.UI.Forms
{
    partial class FrmUsuarios
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblCurso;
        private System.Windows.Forms.Label lblSeccion;
        private System.Windows.Forms.Label lblPadron;
        private System.Windows.Forms.Label lblRol;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtCurso;
        private System.Windows.Forms.TextBox txtSeccion;
        private System.Windows.Forms.TextBox txtPadron;

        private System.Windows.Forms.ComboBox cbRol;

        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnEliminar;

        private System.Windows.Forms.DataGridView dgvUsuarios;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblCurso = new System.Windows.Forms.Label();
            this.lblSeccion = new System.Windows.Forms.Label();
            this.lblPadron = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();

            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtCurso = new System.Windows.Forms.TextBox();
            this.txtSeccion = new System.Windows.Forms.TextBox();
            this.txtPadron = new System.Windows.Forms.TextBox();

            this.cbRol = new System.Windows.Forms.ComboBox();

            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();

            this.dgvUsuarios = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit();
            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(950, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestión de Usuarios";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            this.lblTitulo.Text = "Gestión de Usuarios";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(15, 40, 80);
            this.lblTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblTitulo.AutoSize = true;

            this.lblNombre.Text = "Nombre completo";
            this.lblNombre.Location = new System.Drawing.Point(30, 80);
            this.lblNombre.AutoSize = true;

            this.txtNombre.Location = new System.Drawing.Point(30, 105);
            this.txtNombre.Size = new System.Drawing.Size(230, 23);

            this.lblMatricula.Text = "Matrícula";
            this.lblMatricula.Location = new System.Drawing.Point(280, 80);
            this.lblMatricula.AutoSize = true;

            this.txtMatricula.Location = new System.Drawing.Point(280, 105);
            this.txtMatricula.Size = new System.Drawing.Size(140, 23);

            this.lblPassword.Text = "Contraseña";
            this.lblPassword.Location = new System.Drawing.Point(440, 80);
            this.lblPassword.AutoSize = true;

            this.txtPassword.Location = new System.Drawing.Point(440, 105);
            this.txtPassword.Size = new System.Drawing.Size(140, 23);
            this.txtPassword.PasswordChar = '●';

            this.lblCurso.Text = "Curso";
            this.lblCurso.Location = new System.Drawing.Point(30, 145);
            this.lblCurso.AutoSize = true;

            this.txtCurso.Location = new System.Drawing.Point(30, 170);
            this.txtCurso.Size = new System.Drawing.Size(100, 23);

            this.lblSeccion.Text = "Sección";
            this.lblSeccion.Location = new System.Drawing.Point(150, 145);
            this.lblSeccion.AutoSize = true;

            this.txtSeccion.Location = new System.Drawing.Point(150, 170);
            this.txtSeccion.Size = new System.Drawing.Size(100, 23);

            this.lblPadron.Text = "Padrón";
            this.lblPadron.Location = new System.Drawing.Point(270, 145);
            this.lblPadron.AutoSize = true;

            this.txtPadron.Location = new System.Drawing.Point(270, 170);
            this.txtPadron.Size = new System.Drawing.Size(100, 23);

            this.lblRol.Text = "Rol";
            this.lblRol.Location = new System.Drawing.Point(390, 145);
            this.lblRol.AutoSize = true;

            this.cbRol.Location = new System.Drawing.Point(390, 170);
            this.cbRol.Size = new System.Drawing.Size(130, 23);
            this.cbRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRol.Items.AddRange(new object[] { "votante", "admin" });
            this.cbRol.SelectedIndex = 0;

            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.Location = new System.Drawing.Point(610, 102);
            this.btnRegistrar.Size = new System.Drawing.Size(130, 38);
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(760, 102);
            this.btnEliminar.Size = new System.Drawing.Size(130, 38);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.dgvUsuarios.Location = new System.Drawing.Point(30, 230);
            this.dgvUsuarios.Size = new System.Drawing.Size(860, 290);
            this.dgvUsuarios.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsuarios.RowHeadersVisible = false;
            this.dgvUsuarios.AllowUserToAddRows = false;
            this.dgvUsuarios.ReadOnly = true;
            this.dgvUsuarios.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblMatricula);
            this.Controls.Add(this.txtMatricula);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblCurso);
            this.Controls.Add(this.txtCurso);
            this.Controls.Add(this.lblSeccion);
            this.Controls.Add(this.txtSeccion);
            this.Controls.Add(this.lblPadron);
            this.Controls.Add(this.txtPadron);
            this.Controls.Add(this.lblRol);
            this.Controls.Add(this.cbRol);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgvUsuarios);

            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}