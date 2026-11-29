using ClientApp.Protocols;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace ClientApp.Network
{
    public class SocketClient
    {
        private TcpClient _client;
        private NetworkStream _stream;

        // Event bắn dữ liệu gói tin hoàn chỉnh về cho tầng Service/UI
        public event EventHandler<PacketReceivedEventArgs> OnPacketReceived;

        // Event thông báo khi bị ngắt kết nối đột ngột
        public event EventHandler OnDisconnected;

        public bool IsConnected => _client?.Connected ?? false;

        public async Task<bool> ConnectAsync(string ip, int port)
        {
            if (IsConnected) return true;

            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(ip, port);

                _stream = _client.GetStream();

                await ReceiveLoopAsync();
            }
            catch 
            {
                return false;
            }

            return true;
        }

        public async Task SendAsync(byte[] data)
        {
            if (!IsConnected) return;

            try
            {
                await _stream.WriteAsync(data, 0, data.Length);
                await _stream.FlushAsync();
            }
            catch
            {
                Disconnect();
            }
        }

        private async Task ReceiveLoopAsync()
        {
            byte[] headerBuffer = new byte[PacketHeader.HEADER_SIZE];
            try
            {
                while (IsConnected)
                {
                    int bytesRead = await ReadExactAsync(headerBuffer, PacketHeader.HEADER_SIZE);
                    if (bytesRead == 0) break;

                    var header = PacketFormatter.ReadHeader(headerBuffer);

                    byte[] bodyBuffer = new byte[header.BodyLength];

                    if (header.BodyLength > 0)
                    {
                        int bodyBytesRead = await ReadExactAsync(bodyBuffer, header.BodyLength);
                        if (bodyBytesRead == 0) break;
                    }
                    OnPacketReceived?.Invoke(this, new PacketReceivedEventArgs(header.CommandId, bodyBuffer));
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

        /// <summary>
        /// Hàm đảm bảo đọc ĐỦ chính xác N bytes (Xử lý xé gói TCP Segment)
        /// </summary>
        private async Task<int> ReadExactAsync(byte[] buffer, int size)
        {
            int totalBytesRead = 0;
            while (totalBytesRead < size)
            {
                int bytesRead = await _stream.ReadAsync(buffer, totalBytesRead, size - totalBytesRead);
                if (bytesRead == 0) return 0;

                totalBytesRead += bytesRead;
            }

            return totalBytesRead;
        }

        public void Disconnect()
        {
            if (!IsConnected) return;

            _stream?.Close();
            _stream?.Dispose();

            _client?.Close();
            _client?.Dispose();

            _stream = null;
            _client = null;

            OnDisconnected?.Invoke(this, EventArgs.Empty);
        }
    }
}
