using SistemaVotaciones.UI.Forms;
using System;
using System.Windows.Forms;

namespace SistemaVotaciones
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new FrmLogin());
        }
    }
}