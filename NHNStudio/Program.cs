using System;
using System.Windows.Forms;
using NHNStudio.Forms;

namespace NHNStudio
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Create necessary directories
            System.IO.Directory.CreateDirectory(@"C:\NHNStudio\Receipts");
            System.IO.Directory.CreateDirectory(@"C:\NHNStudio\Reports");

            Application.Run(new LoginForm());
        }
    }
}
