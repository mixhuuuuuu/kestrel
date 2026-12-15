using System;
using System.Windows.Forms;

namespace Kestrel
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length >= 2 && string.Equals(args[0], "--selftest", StringComparison.OrdinalIgnoreCase))
                return SelfTest.Run(args[1]);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            using (var window = new GameWindow())
                Application.Run(window);

            return 0;
        }
    }
}
