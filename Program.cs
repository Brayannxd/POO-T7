using System;
using System.Windows.Forms;
using CentroSaludIbarra.Forms;

namespace CentroSaludIbarra
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new FormLogin());
        }
    }
}
