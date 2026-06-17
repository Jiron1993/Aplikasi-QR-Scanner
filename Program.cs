#nullable enable

using QRApp.Forms;

namespace QRApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // High DPI support
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.Run(new MainForm());
    }
}
