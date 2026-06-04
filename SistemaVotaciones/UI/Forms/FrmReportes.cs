using Microsoft.Reporting.WinForms;
using SistemaVotaciones.BLL;
using System;
using System.Data;
using System.Windows.Forms;

namespace SistemaVotaciones.UI.Forms
{
    public partial class FrmReportes : Form
    {
        private PlanchaBLL planchaBLL = new PlanchaBLL();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            CargarReportePlanchas();
        }

        private void CargarReportePlanchas()
        {
            DataTable tabla = new DataTable();

            tabla.Columns.Add("Id", typeof(int));
            tabla.Columns.Add("Nombre", typeof(string));
            tabla.Columns.Add("Color", typeof(string));
            tabla.Columns.Add("Activa", typeof(bool));

            foreach (var p in planchaBLL.ObtenerTodas())
            {
                tabla.Rows.Add(
                    p.PlanchaId,
                    p.Nombre,
                    "Azul",
                    true
                );
            }

            reportViewer1.LocalReport.DataSources.Clear();

            reportViewer1.LocalReport.ReportEmbeddedResource =
                "SistemaVotaciones.Reports.RptPlanchas.rdlc";

            ReportDataSource fuente = new ReportDataSource(
                "dsPlanchas",
                tabla
            );

            reportViewer1.LocalReport.DataSources.Add(fuente);
            reportViewer1.RefreshReport();
        }
    }
}