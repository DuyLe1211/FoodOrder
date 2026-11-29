using ClientApp.Forms;

namespace ClientApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormSignUp());
        }
    }
}