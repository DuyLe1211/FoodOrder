using Server.Forms;
using Server.Network;
using Server.Services;

namespace Server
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
            var orderRepository = new Server.Data.OrderRepository();
            var orderService = new Server.Services.OrderService(orderRepository);
            var menuService = new Server.Services.MenuService();
            var handler = new RequestHandler(authService, orderService, menuService);
            var server = new ServerListener("127.0.0.1", 8080, handler);

            var _cts = new CancellationTokenSource();
            server.StartListening(_cts.Token);

            ApplicationConfiguration.Initialize();
            Application.Run(new ServerForm(server));
        }
    }
}