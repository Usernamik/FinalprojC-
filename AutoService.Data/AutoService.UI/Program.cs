using System;
using System.Windows.Forms;
using AutoService.UI;

namespace AutoService.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            DatabaseInitializer.Initialize();
            Application.Run(new MainForm());
        }
    }
}
