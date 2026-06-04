namespace SistemaVotaciones.UI.Forms
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtMatricula;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(900, 550);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inicio de Sesión";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            this.pnlLogin.Size = new System.Drawing.Size(380, 360);
            this.pnlLogin.Location = new System.Drawing.Point(260, 90);
            this.pnlLogin.BackColor = System.Drawing.Color.White;

            this.lblTitulo.Text = "Sistema de Votaciones";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(26, 58, 107);
            this.lblTitulo.Location = new System.Drawing.Point(45, 35);
            this.lblTitulo.AutoSize = true;

            this.lblSubtitulo.Text = "Acceso al sistema";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitulo.Location = new System.Drawing.Point(125, 75);
            this.lblSubtitulo.AutoSize = true;

            this.lblMatricula.Text = "Matrícula / Usuario";
            this.lblMatricula.Location = new System.Drawing.Point(45, 125);
            this.lblMatricula.AutoSize = true;

            this.txtMatricula.Location = new System.Drawing.Point(45, 150);
            this.txtMatricula.Size = new System.Drawing.Size(290, 23);

            this.lblPassword.Text = "Contraseña";
            this.lblPassword.Location = new System.Drawing.Point(45, 190);
            this.lblPassword.AutoSize = true;

            this.txtPassword.Location = new System.Drawing.Point(45, 215);
            this.txtPassword.Size = new System.Drawing.Size(290, 23);
            this.txtPassword.PasswordChar = '●';

            this.btnLogin.Text = "INICIAR SESIÓN";
            this.btnLogin.Location = new System.Drawing.Point(45, 270);
            this.btnLogin.Size = new System.Drawing.Size(290, 40);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.pnlLogin.Controls.Add(this.lblTitulo);
            this.pnlLogin.Controls.Add(this.lblSubtitulo);
            this.pnlLogin.Controls.Add(this.lblMatricula);
            this.pnlLogin.Controls.Add(this.txtMatricula);
            this.pnlLogin.Controls.Add(this.lblPassword);
            this.pnlLogin.Controls.Add(this.txtPassword);
            this.pnlLogin.Controls.Add(this.btnLogin);

            this.Controls.Add(this.pnlLogin);
        }
    }
}