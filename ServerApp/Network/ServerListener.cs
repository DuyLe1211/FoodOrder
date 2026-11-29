using ClientApp.Protocols;
using ServerApp.Network;
using ServerApp.Protocols;
using System.Diagnostics.Eventing.Reader;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace ServerApp.Network
{
    public class ServerListener
    {
        public static TcpListener? server;
        public static bool _isLitening = false;
        public static async Task StartListening(string ip, int port)
        {
            try
            {
                IPAddress ipAddress = IPAddress.Parse(ip);
                server = new TcpListener(ipAddress, port);

                _isLitening = true;

                server.Start();
                await ListenConnectionLoopAsync();
            } 
            catch
            {

            }
        }

        public static async Task ListenConnectionLoopAsync()
        {
            try
            {
                while (_isLitening && server != null) 
                {
                    using TcpClient client = await server.AcceptTcpClientAsync();

                    var clientHandler = new ClientHandler(client);
                    _ = Task.Run(() => clientHandler.StartProcessingAsync());
                }
            }
            catch
            {

            }
        }
    }
}
