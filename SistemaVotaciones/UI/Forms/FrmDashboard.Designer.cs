using System.Drawing;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    partial class FrmDashboard
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;

        private Panel cardUsuarios;
        private Panel cardPlanchas;
        private Panel cardVotos;
        private Panel cardNulos;

        private Label lblUsuariosTitulo;
        private Label lblPlanchasTitulo;
        private Label lblVotosTitulo;
        private Label lblNulosTitulo;

        public Label lblUsuarios;
        public Label lblPlanchas;
        public Label lblVotos;
        public Label lblNulos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.cardUsuarios = new System.Windows.Forms.Panel();
            this.lblUsuariosTitulo = new System.Windows.Forms.Label();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.cardPlanchas = new System.Windows.Forms.Panel();
            this.lblPlanchasTitulo = new System.Windows.Forms.Label();
            this.lblPlanchas = new System.Windows.Forms.Label();
            this.cardVotos = new System.Windows.Forms.Panel();
            this.lblVotosTitulo = new System.Windows.Forms.Label();
            this.lblVotos = new System.Windows.Forms.Label();
            this.cardNulos = new System.Windows.Forms.Panel();
            this.lblNulosTitulo = new System.Windows.Forms.Label();
            this.lblNulos = new System.Windows.Forms.Label();
            this.cardUsuarios.SuspendLayout();
            this.cardPlanchas.SuspendLayout();
            this.cardVotos.SuspendLayout();
            this.cardNulos.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(35, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(287, 41);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Dashboard General";
            // 
            // cardUsuarios
            // 
            this.cardUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cardUsuarios.Controls.Add(this.lblUsuariosTitulo);
            this.cardUsuarios.Controls.Add(this.lblUsuarios);
            this.cardUsuarios.Location = new System.Drawing.Point(40, 110);
            this.cardUsuarios.Name = "cardUsuarios";
            this.cardUsuarios.Size = new System.Drawing.Size(360, 130);
            this.cardUsuarios.TabIndex = 1;
            // 
            // lblUsuariosTitulo
            // 
            this.lblUsuariosTitulo.AutoSize = true;
            this.lblUsuariosTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUsuariosTitulo.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblUsuariosTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblUsuariosTitulo.Name = "lblUsuariosTitulo";
            this.lblUsuariosTitulo.Size = new System.Drawing.Size(153, 20);
            this.lblUsuariosTitulo.TabIndex = 0;
            this.lblUsuariosTitulo.Text = "Usuarios registrados";
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.AutoSize = true;
            this.lblUsuarios.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblUsuarios.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblUsuarios.Location = new System.Drawing.Point(30, 55);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(44, 51);
            this.lblUsuarios.TabIndex = 1;
            this.lblUsuarios.Text = "0";
            // 
            // cardPlanchas
            // 
            this.cardPlanchas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cardPlanchas.Controls.Add(this.lblPlanchasTitulo);
            this.cardPlanchas.Controls.Add(this.lblPlanchas);
            this.cardPlanchas.Location = new System.Drawing.Point(450, 110);
            this.cardPlanchas.Name = "cardPlanchas";
            this.cardPlanchas.Size = new System.Drawing.Size(360, 130);
            this.cardPlanchas.TabIndex = 2;
            // 
            // lblPlanchasTitulo
            // 
            this.lblPlanchasTitulo.AutoSize = true;
            this.lblPlanchasTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPlanchasTitulo.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblPlanchasTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblPlanchasTitulo.Name = "lblPlanchasTitulo";
            this.lblPlanchasTitulo.Size = new System.Drawing.Size(122, 20);
            this.lblPlanchasTitulo.TabIndex = 0;
            this.lblPlanchasTitulo.Text = "Planchas activas";
            // 
            // lblPlanchas
            // 
            this.lblPlanchas.AutoSize = true;
            this.lblPlanchas.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblPlanchas.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblPlanchas.Location = new System.Drawing.Point(30, 55);
            this.lblPlanchas.Name = "lblPlanchas";
            this.lblPlanchas.Size = new System.Drawing.Size(44, 51);
            this.lblPlanchas.TabIndex = 1;
            this.lblPlanchas.Text = "0";
            // 
            // cardVotos
            // 
            this.cardVotos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cardVotos.Controls.Add(this.lblVotosTitulo);
            this.cardVotos.Controls.Add(this.lblVotos);
            this.cardVotos.Location = new System.Drawing.Point(40, 290);
            this.cardVotos.Name = "cardVotos";
            this.cardVotos.Size = new System.Drawing.Size(360, 130);
            this.cardVotos.TabIndex = 3;
            // 
            // lblVotosTitulo
            // 
            this.lblVotosTitulo.AutoSize = true;
            this.lblVotosTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblVotosTitulo.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblVotosTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblVotosTitulo.Name = "lblVotosTitulo";
            this.lblVotosTitulo.Size = new System.Drawing.Size(114, 20);
            this.lblVotosTitulo.TabIndex = 0;
            this.lblVotosTitulo.Text = "Votos emitidos";
            // 
            // lblVotos
            // 
            this.lblVotos.AutoSize = true;
            this.lblVotos.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblVotos.ForeColor = System.Drawing.Color.MediumPurple;
            this.lblVotos.Location = new System.Drawing.Point(30, 55);
            this.lblVotos.Name = "lblVotos";
            this.lblVotos.Size = new System.Drawing.Size(44, 51);
            this.lblVotos.TabIndex = 1;
            this.lblVotos.Text = "0";
            // 
            // cardNulos
            // 
            this.cardNulos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(60)))));
            this.cardNulos.Controls.Add(this.lblNulosTitulo);
            this.cardNulos.Controls.Add(this.lblNulos);
            this.cardNulos.Location = new System.Drawing.Point(450, 290);
            this.cardNulos.Name = "cardNulos";
            this.cardNulos.Size = new System.Drawing.Size(360, 130);
            this.cardNulos.TabIndex = 4;
            // 
            // lblNulosTitulo
            // 
            this.lblNulosTitulo.AutoSize = true;
            this.lblNulosTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNulosTitulo.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblNulosTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblNulosTitulo.Name = "lblNulosTitulo";
            this.lblNulosTitulo.Size = new System.Drawing.Size(91, 20);
            this.lblNulosTitulo.TabIndex = 0;
            this.lblNulosTitulo.Text = "Votos nulos";
            // 
            // lblNulos
            // 
            this.lblNulos.AutoSize = true;
            this.lblNulos.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblNulos.ForeColor = System.Drawing.Color.Red;
            this.lblNulos.Location = new System.Drawing.Point(30, 55);
            this.lblNulos.Name = "lblNulos";
            this.lblNulos.Size = new System.Drawing.Size(44, 51);
            this.lblNulos.TabIndex = 1;
            this.lblNulos.Text = "0";
            // 
            // FrmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(27)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(950, 560);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.cardUsuarios);
            this.Controls.Add(this.cardPlanchas);
            this.Controls.Add(this.cardVotos);
            this.Controls.Add(this.cardNulos);
            this.Name = "FrmDashboard";
            this.Text = "Dashboard";
            this.cardUsuarios.ResumeLayout(false);
            this.cardUsuarios.PerformLayout();
            this.cardPlanchas.ResumeLayout(false);
            this.cardPlanchas.PerformLayout();
            this.cardVotos.ResumeLayout(false);
            this.cardVotos.PerformLayout();
            this.cardNulos.ResumeLayout(false);
            this.cardNulos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}