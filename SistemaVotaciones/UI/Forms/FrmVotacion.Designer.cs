namespace SistemaVotaciones.UI.Forms
{
    partial class FrmVotacion
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlPlanchas;
        private System.Windows.Forms.Button btnVotoNulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlPlanchas = new System.Windows.Forms.Panel();
            this.btnVotoNulo = new System.Windows.Forms.Button();

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(820, 450);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Text = "Emitir Voto";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(820, 85);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 58, 107);

            this.lblTitulo.Text = "Emitir Voto";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(25, 15);
            this.lblTitulo.AutoSize = true;

            this.lblSubtitulo.Text = "Selecciona la plancha de tu preferencia";
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSubtitulo.Location = new System.Drawing.Point(28, 52);
            this.lblSubtitulo.AutoSize = true;

            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);

            this.pnlPlanchas.Location = new System.Drawing.Point(20, 105);
            this.pnlPlanchas.Size = new System.Drawing.Size(780, 300);
            this.pnlPlanchas.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlPlanchas.AutoScroll = true;

            this.btnVotoNulo.Text = "VOTO NULO";
            this.btnVotoNulo.Location = new System.Drawing.Point(300, 410);
            this.btnVotoNulo.Size = new System.Drawing.Size(220, 35);
            this.btnVotoNulo.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnVotoNulo.ForeColor = System.Drawing.Color.White;
            this.btnVotoNulo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVotoNulo.FlatAppearance.BorderSize = 0;
            this.btnVotoNulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnVotoNulo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVotoNulo.Click += new System.EventHandler(this.btnVotoNulo_Click);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlPlanchas);
            this.Controls.Add(this.btnVotoNulo);

            this.Load += new System.EventHandler(this.FrmVotacion_Load);

            this.ResumeLayout(false);
        }
    }
}