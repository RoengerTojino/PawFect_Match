namespace PawFect_Match
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                PawFect_Match.Services.DatabaseInitializer.Initialize();
                PawFect_Match.Services.SeedDataRunner.Run();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database initialization failed.\n\n" + ex.Message,
                    "PawFect Match - Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            Application.Run(new LOG_IN());
        }
    }
}