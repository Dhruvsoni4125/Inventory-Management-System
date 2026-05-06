namespace InventoryManagementSystem
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());
            }
            catch (Exception exception)
            {
                File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "startup-error.log"), exception + Environment.NewLine + Environment.NewLine);
                MessageBox.Show(exception.ToString(), "Inventory Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
