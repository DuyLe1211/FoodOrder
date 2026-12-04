using Client.Network;
using Client.Services;

namespace Client
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var authService = new AuthService();
            var clientSocket = new ClientSocket("127.0.0.1", 8080);
            _ = clientSocket.ConnectAsync();

            ApplicationConfiguration.Initialize();
            //Application.Run(new LogInForm(authService, clientSocket));
            Application.Run(new Client.Forms.OrderDetailForm());

        }
    }
}