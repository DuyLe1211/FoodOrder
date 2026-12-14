using Server.Network.Events;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace Server.Network
{
    public class ClientSession
    {
        public event EventHandler? Disconnected;
        public event EventHandler<PacketReceivedEventArgs> SessionPacketReceived;
        private TcpClient _client;
        private NetworkStream _stream;
        private RequestHandler _handler;

        public ClientSession(TcpClient client, RequestHandler handler)
        {
            _client = client;
            _stream = client.GetStream();
            _handler = handler;
        }

        public async Task RunSessionAsync(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var packet = await PacketStream.ReadPacketAsync(_stream);

                    if (packet.BodyLength == -1)
                    {
                        Debug.WriteLine("It's break ---------------------------------------------------");
                        break;
                    }
                    Debug.WriteLine("New packettttttttttttttttttttttttt");
                    SessionPacketReceived.Invoke(this, new PacketReceivedEventArgs(packet));

                    await _handler.SwitchAsync(_stream, packet);
                }
            }
            catch
            {

            }
            finally
            {
                Disconnect();
            }
        }

        public NetworkStream GetStream()
        {
            return _stream;
        }

        public void Disconnect()
        {
            Disconnected?.Invoke(this, EventArgs.Empty);
            _client?.Dispose();
            _stream?.Dispose();
        }
    }
}
