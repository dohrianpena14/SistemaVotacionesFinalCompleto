using SistemaVotaciones.BLL;
using SistemaVotaciones.Models;
using SistemaVotaciones.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmVotacion : Form
    {
        private readonly PlanchaBLL planchaBLL = new PlanchaBLL();
        private readonly VotoBLL votoBLL = new VotoBLL();

        public FrmVotacion()
        {
            InitializeComponent();
        }

        private void FrmVotacion_Load(object sender, EventArgs e)
        {
            if (Sesion.UsuarioActual == null)
            {
                MessageBox.Show("No hay usuario en sesión.");
                this.Close();
                return;
            }

            if (Sesion.UsuarioActual.YaVoto)
            {
                MessageBox.Show("Este usuario ya emitió su voto.");
                this.Close();
                return;
            }

            CargarPlanchas();
        }

        private void CargarPlanchas()
        {
            pnlPlanchas.Controls.Clear();

            List<Plancha> planchas = planchaBLL.ObtenerTodas();

            int x = 15;
            int y = 15;

            foreach (Plancha plancha in planchas)
            {
                Panel tarjeta = CrearTarjetaPlancha(plancha);
                tarjeta.Location = new Point(x, y);
                pnlPlanchas.Controls.Add(tarjeta);

                x += 200;
            }
        }

        private Panel CrearTarjetaPlancha(Plancha plancha)
        {
            Panel card = new Panel();
            card.Size = new Size(180, 290);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label lblLogo = new Label();
            lblLogo.Text = "LOGO";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.BackColor = Color.FromArgb(26, 58, 107);
            lblLogo.Location = new Point(30, 15);
            lblLogo.Size = new Size(120, 75);

            Label lblNombre = new Label();
            lblNombre.Text = plancha.Nombre;
            lblNombre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNombre.TextAlign = ContentAlignment.MiddleCenter;
            lblNombre.Location = new Point(10, 100);
            lblNombre.Size = new Size(160, 45);

            Label lblInfo = new Label();
            lblInfo.Text =
                "• Plancha estudiantil" + Environment.NewLine +
                "• Votos actuales: " + plancha.Votos;
            lblInfo.Font = new Font("Segoe UI", 9F);
            lblInfo.ForeColor = Color.FromArgb(51, 65, 85);
            lblInfo.Location = new Point(15, 155);
            lblInfo.Size = new Size(150, 65);

            Button btnVotar = new Button();
            btnVotar.Text = "VOTAR";
            btnVotar.Size = new Size(140, 35);
            btnVotar.Location = new Point(20, 240);
            btnVotar.BackColor = Color.FromArgb(37, 99, 235);
            btnVotar.ForeColor = Color.White;
            btnVotar.FlatStyle = FlatStyle.Flat;
            btnVotar.FlatAppearance.BorderSize = 0;
            btnVotar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVotar.Cursor = Cursors.Hand;
            btnVotar.Tag = plancha;

            btnVotar.Click += BtnVotar_Click;

            card.Controls.Add(lblLogo);
            card.Controls.Add(lblNombre);
            card.Controls.Add(lblInfo);
            card.Controls.Add(btnVotar);

            return card;
        }

        private void BtnVotar_Click(object sender, EventArgs e)
        {
            Button boton = sender as Button;

            if (boton == null || boton.Tag == null)
                return;

            Plancha plancha = boton.Tag as Plancha;

            DialogResult r = MessageBox.Show(
                "¿Confirmas tu voto por la plancha " + plancha.Nombre + "?",
                "Confirmar voto",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (r == DialogResult.Yes)
            {
                votoBLL.RegistrarVoto(
                    Sesion.UsuarioActual.UsuarioId,
                    plancha.PlanchaId
                );

                Sesion.UsuarioActual.YaVoto = true;

                MessageBox.Show("Voto registrado correctamente.");

                this.Close();
            }
        }

        private void btnVotoNulo_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Confirmas que deseas emitir voto nulo?",
                "Confirmar voto nulo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (r == DialogResult.Yes)
            {
                votoBLL.RegistrarVoto(
                    Sesion.UsuarioActual.UsuarioId,
                    null
                );

                Sesion.UsuarioActual.YaVoto = true;

                MessageBox.Show("Voto nulo registrado correctamente.");

                this.Close();
            }
        }
    }
}