namespace Kampus
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Create the database file, tables and starting data before the first window opens
            bool needsAdmin;
            try
            {
                Database.Initialize();
                needsAdmin = !AuthService.AdminExists();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The Kampüs database could not be opened.\n\n" + ex.Message +
                    "\n\nFile: " + Database.FilePath, "Kampüs", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // First launch (or an older database): the application has no administrator yet
            if (needsAdmin)
            {
                using (AdminSetupForm setup = new AdminSetupForm())
                {
                    if (setup.ShowDialog() != DialogResult.OK) return;
                }
            }

            // The login form is the first window. After a correct login it opens the main window.
            Application.Run(new LoginForm());
        }
    }
}