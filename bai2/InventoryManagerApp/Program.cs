using System;
using System.Windows.Forms;
using InventoryManagerApp.GUI;

namespace InventoryManagerApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmInventoryManager());
        }
    }
}