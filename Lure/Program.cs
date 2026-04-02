using Lure.UI;

namespace Lure;

static class Program
{
    [STAThread]
    static void Main()
    {
        using var mutex = new Mutex(true, "Lure_SingleInstance", out bool isNew);
        if (!isNew)
        {
            MessageBox.Show("Lure is already running.", "Lure", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApplicationContext());
    }
}
