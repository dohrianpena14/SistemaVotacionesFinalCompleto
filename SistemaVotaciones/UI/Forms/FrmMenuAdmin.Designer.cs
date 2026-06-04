namespace SistemaVotaciones.UI.Forms
{
    partial class FrmMenuAdmin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlHeader;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBienvenido;
        private System.Windows.Forms.Label lblRol;

        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnPlanchas;
        private System.Windows.Forms.Button btnVotacion;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnCerrarSesion;

        private System.Windows.Forms.PictureBox pictureBoxLogo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();

            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblBienvenido = new System.Windows.Forms.Label();
            this.lblRol = new System.Windows.Forms.Label();

            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnPlanchas = new System.Windows.Forms.Button();
            this.btnVotacion = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();

            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();

            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();

            this.SuspendLayout();

          
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menú Administrador";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

           
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 70;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 40, 80);

           
            this.lblTitulo.Text = "SISTEMA DE VOTACIONES";
            this.lblTitulo.Font = new System.Drawing.Font(
                "Segoe UI",
                15F,
                System.Drawing.FontStyle.Bold
            );

            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(250, 20);
            this.lblTitulo.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblTitulo);

         
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Width = 230;

            this.pnlMenu.BackColor =
                System.Drawing.Color.FromArgb(26, 58, 107);

            
            this.lblBienvenido.Text = "Bienvenido";
            this.lblBienvenido.ForeColor = System.Drawing.Color.White;

            this.lblBienvenido.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F,
                    System.Drawing.FontStyle.Bold
                );

            this.lblBienvenido.Location =
                new System.Drawing.Point(15, 100);

            this.lblBienvenido.AutoSize = true;

        
            this.lblRol.Text = "Rol";
            this.lblRol.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblRol.Location = new System.Drawing.Point(15, 125);
            this.lblRol.AutoSize = true;

    
            ConfigurarBoton(this.btnDashboard, "DASHBOARD", 170);
            ConfigurarBoton(this.btnUsuarios, "USUARIOS", 220);
            ConfigurarBoton(this.btnPlanchas, "PLANCHAS", 270);
            ConfigurarBoton(this.btnVotacion, "VOTACIÓN", 320);
            ConfigurarBoton(this.btnReportes, "REPORTES", 370);

          
            this.btnCerrarSesion.Text = "CERRAR SESIÓN";

            this.btnCerrarSesion.Size =
                new System.Drawing.Size(185, 38);

            this.btnCerrarSesion.Location =
                new System.Drawing.Point(20, 520);

            this.btnCerrarSesion.BackColor =
                System.Drawing.Color.FromArgb(220, 38, 38);

            this.btnCerrarSesion.ForeColor =
                System.Drawing.Color.White;

            this.btnCerrarSesion.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnCerrarSesion.FlatAppearance.BorderSize = 0;

            this.btnCerrarSesion.Click +=
                new System.EventHandler(this.btnCerrarSesion_Click);

         
            string rutaLogo = System.IO.Path.Combine(
                System.Windows.Forms.Application.StartupPath,
                "Resources",
                "logo.png"
            );

            if (System.IO.File.Exists(rutaLogo))
            {
                this.pictureBoxLogo.Image =
                    System.Drawing.Image.FromFile(rutaLogo);
            }

            this.pictureBoxLogo.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pictureBoxLogo.Location =
                new System.Drawing.Point(300, 120);

            this.pictureBoxLogo.Size =
                new System.Drawing.Size(500, 350);

        
            this.btnDashboard.Click +=
                new System.EventHandler(this.btnDashboard_Click);

            this.btnUsuarios.Click +=
                new System.EventHandler(this.btnUsuarios_Click);

            this.btnPlanchas.Click +=
                new System.EventHandler(this.btnPlanchas_Click);

            this.btnVotacion.Click +=
                new System.EventHandler(this.btnVotacion_Click);

            this.btnReportes.Click +=
                new System.EventHandler(this.btnReportes_Click);

          
            this.pnlMenu.Controls.Add(this.lblBienvenido);
            this.pnlMenu.Controls.Add(this.lblRol);

            this.pnlMenu.Controls.Add(this.btnDashboard);
            this.pnlMenu.Controls.Add(this.btnUsuarios);
            this.pnlMenu.Controls.Add(this.btnPlanchas);
            this.pnlMenu.Controls.Add(this.btnVotacion);
            this.pnlMenu.Controls.Add(this.btnReportes);
            this.pnlMenu.Controls.Add(this.btnCerrarSesion);

         
            this.Controls.Add(this.pictureBoxLogo);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();

            this.ResumeLayout(false);
        }

        private void ConfigurarBoton(
            System.Windows.Forms.Button btn,
            string texto,
            int y)
        {
            btn.Text = texto;

            btn.Size = new System.Drawing.Size(185, 38);

            btn.Location =
                new System.Drawing.Point(20, y);

            btn.BackColor =
                System.Drawing.Color.FromArgb(37, 99, 235);

            btn.ForeColor =
                System.Drawing.Color.White;

            btn.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            btn.FlatAppearance.BorderSize = 0;

            btn.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F,
                    System.Drawing.FontStyle.Bold
                );
        }
    }
}