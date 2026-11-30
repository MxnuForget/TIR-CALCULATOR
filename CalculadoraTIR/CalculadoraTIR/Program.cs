using System;
using System.Windows.Forms;

namespace CalculadoraTIR
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (FormBienvenida bienvenida = new FormBienvenida())
            {
                bienvenida.ShowDialog();
            }
            Application.Run(new Form1());
        }
    }
}
