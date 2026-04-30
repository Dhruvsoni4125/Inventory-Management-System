namespace InventoryManagementSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) => LogException(args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                LogException(exception);
            }
        };

        try
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
        catch (Exception exception)
        {
            LogException(exception);
            MessageBox.Show(exception.ToString(), "Inventory Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void LogException(Exception exception)
    {
        var logPath = Path.Combine(AppContext.BaseDirectory, "startup-error.log");
        File.AppendAllText(logPath, $"[{DateTime.Now:O}] {exception}\r\n\r\n");
    }
}
