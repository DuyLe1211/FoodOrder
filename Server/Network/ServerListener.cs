using Server.Network.Events;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server.Network
{
    public class ServerListener
    {
        public event EventHandler<PacketReceivedEventArgs> PacketReceived;
        private static List<ClientSession> _sessions = new List<ClientSession>();
        private readonly string _ip;
        private readonly int _port;
        private readonly RequestHandler _handler;

        private TcpListener? _server;

        public bool IsListening { get {  return _server != null; }  }

        public ServerListener(string ip, int port, RequestHandler handler)
        {
            _ip = ip;
            _port = port;
            _handler = handler;
        }

        public bool StartListening(CancellationToken token)
        {
            if (IsListening) return true;
            try
            {
                var ipAddress = IPAddress.Parse(_ip);
                _server = new TcpListener(ipAddress, _port);

                _server.Start();

                _ = Task.Run(() => ReceiveConnectionAsync(token));

                return true;
            }
            catch
            {
                _server = null;
                return false;
            }
        }

        public async Task ReceiveConnectionAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested && _server != null)
                {
                    var client = await _server.AcceptTcpClientAsync(token);

                    var clientSession = new ClientSession(client, _handler);

                    clientSession.SessionPacketReceived += OnSessionPacketReceived;
                    clientSession.Disconnected += OnCLientSessionDisconnected;

                    _sessions.Add(clientSession);

                    _ = Task.Run(() => clientSession.RunSessionAsync(token));
                }
            }
            finally
            {
                ShutDown();
            }
        }

        public async static Task BroadcastAsync(byte[] packetBytes)
        {
            foreach (var session in _sessions)
            {
                await PacketStream.WriteAsync(session.GetStream(), packetBytes);
            }
        }

        private void OnCLientSessionDisconnected(object? sender, EventArgs e)
        {
            var clientSession = (ClientSession)sender!;

            _sessions.Remove(clientSession);
        }

        private void OnSessionPacketReceived(object? sender, PacketReceivedEventArgs e)
        {
            PacketReceived?.Invoke(this, e);
        }

        private void ShutDown()
        {
            _server?.Dispose();
            _server = null;
        }
    }
}
