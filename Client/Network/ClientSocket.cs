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
        public event Action? MenuUpdated;
        public event Action? OrderUpdated;

        /// Bắn ra khi kết nối tới server bị mất ngoài ý muốn. Chạy trên luồng nền: Form phải BeginInvoke.
        public event Action? ConnectionLost;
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
                    var stream = _client.GetStream();
                    _stream = stream;
                    _ = Task.Run(() => ReceiveLoopAsync(stream));
                    return;
                }
                catch
                {
                    Disconnect();
                    await Task.Delay(300);
                }
            }
        }

        private async Task ReceiveLoopAsync(NetworkStream stream)
        {
            try
            {
                while (true)
                {
                    var packet = await PacketStream.ReadPacketAsync(stream);
                    if (packet.Type == MessageType.ERR_ConnectionClosed) break;

                    if ((int)packet.Type > 8000 && (int)packet.Type < 9000)
                    {
                        // Lỗi trong handler của Form không được làm chết vòng nhận
                        try { HandleEventFromServer(packet.Type); }
                        catch (Exception ex) { Debug.WriteLine($"[ClientSocket] Handler {packet.Type} lỗi: {ex}"); }
                        continue;
                    }

                    if (Pending.TryRemove(packet.Type, out var box)) box.TrySetResult(packet);
                }
            }
            catch (Exception ex)
            {
                // IOException khi server bị tắt đột ngột / mất mạng
                Debug.WriteLine(ex.Message);
            }

            // Stream này đã bị đóng chủ động, hoặc đã có kết nối mới: không làm gì thêm
            if (!ReferenceEquals(_stream, stream)) return;

            Disconnect();

            // Trả kết quả ngay cho các yêu cầu đang chờ (BodyBytes null => service trả null)
            foreach (var key in Pending.Keys)
                if (Pending.TryRemove(key, out var tcs))
                    tcs.TrySetResult(new Packet(MessageType.ERR_ConnectionClosed));

            try { ConnectionLost?.Invoke(); }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }

        private void HandleEventFromServer(MessageType eventType)
        {
            switch (eventType)
            {
                case MessageType.EVT_MenuUpdated:
                    MenuUpdated?.Invoke();
                    break;

                case MessageType.EVT_OrderUpdated:
                    OrderUpdated?.Invoke();
                    break;
            }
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
