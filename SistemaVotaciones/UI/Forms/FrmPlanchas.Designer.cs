namespace SistemaVotaciones.UI.Forms
{
    partial class FrmPlanchas
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvPlanchas;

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
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgvPlanchas = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanchas)).BeginInit();
            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(850, 500);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gestión de Planchas";
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);

            this.lblTitulo.Text = "Gestión de Planchas";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(15, 40, 80);
            this.lblTitulo.Location = new System.Drawing.Point(25, 20);
            this.lblTitulo.AutoSize = true;

            this.lblNombre.Text = "Nombre de la plancha";
            this.lblNombre.Location = new System.Drawing.Point(30, 85);
            this.lblNombre.AutoSize = true;

            this.txtNombre.Location = new System.Drawing.Point(30, 110);
            this.txtNombre.Size = new System.Drawing.Size(260, 23);

            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(320, 103);
            this.btnGuardar.Size = new System.Drawing.Size(130, 38);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(470, 103);
            this.btnEliminar.Size = new System.Drawing.Size(130, 38);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.dgvPlanchas.Location = new System.Drawing.Point(30, 180);
            this.dgvPlanchas.Size = new System.Drawing.Size(780, 280);
            this.dgvPlanchas.BackgroundColor = System.Drawing.Color.White;
            this.dgvPlanchas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPlanchas.RowHeadersVisible = false;
            this.dgvPlanchas.AllowUserToAddRows = false;
            this.dgvPlanchas.ReadOnly = true;
            this.dgvPlanchas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgvPlanchas);

            ((System.ComponentModel.ISupportInitialize)(this.dgvPlanchas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}