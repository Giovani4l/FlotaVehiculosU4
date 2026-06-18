using System;
using System.Windows.Forms;
using FlotaVehiculos.Forms;
namespace FlotaVehiculos
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            try { Application.Run(new MainForm()); }
            catch(Exception ex){ MessageBox.Show(ex.ToString(),"Error fatal",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }
    }
}
