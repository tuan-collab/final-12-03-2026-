using System;
using System.Windows.Forms;
using DeviceManagerApp.GUI;

namespace DeviceManagerApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmDeviceManager());
        }
    }
}