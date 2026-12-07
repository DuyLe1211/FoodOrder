using Shared.Protocol;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection.Metadata;
using System.Text;

namespace Client.Network
{
    public class ClientSocket
    {
        public ConcurrentDictionary<MessageType, TaskCompletionSource<Packet>> Pending;
        private string _ip;
        private int _port;
        private TcpClient? _client;
        private NetworkStream? _stream;

        public bool IsConnect { get {  return _client != null; }  }

        public ClientSocket(string ip, int port)
        {
            _ip = ip;
            _port = port;
            Pending = new ConcurrentDictionary<MessageType, TaskCompletionSource<Packet>>();
        }

        public NetworkStream? GetStream()
        {
            return _stream;
        }

        public async Task ConnectAsync()
        {
            for (int attempt = 1; attempt <= 10; attempt++)
            {
                try
                {
                    _client = new TcpClient();
                    await _client.ConnectAsync(_ip, _port);
                    _stream = _client.GetStream();
                    _ = Task.Run(() => ReceiveLoopAsync());
                    return;
                }
                catch
                {
                    Disconnect();
                    await Task.Delay(300);
                }
            }
        }

        public async Task ReceiveLoopAsync()
        {
            while (true)
            {
                if (_stream == null) break;
                var packet = await PacketStream.ReadPacketAsync(_stream);
                if (packet.Type == MessageType.ERR_ConnectionClosed) break;

                if (Pending.TryRemove(packet.Type, out var box)) box.TrySetResult(packet);
            }
            Disconnect();
        }

        public void Disconnect()
        {
            _client?.Dispose();
            _client = null;
            _stream?.Dispose();
            _stream = null;
        }
    }
}
