
namespace PawFect_Match
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LOG_IN());
        }
    }
}
