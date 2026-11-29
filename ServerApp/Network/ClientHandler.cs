using ClientApp.Network;
using ClientApp.Protocols;
using ServerApp.Protocols;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace ServerApp.Network
{
    public class ClientHandler
    {
        private TcpClient? _client;
        private NetworkStream _stream;

        public ClientHandler(TcpClient tcpClient) {
            _client = tcpClient;
            _stream = tcpClient.GetStream();
        }

        public async Task StartProcessingAsync()
        {
            try
            {
                await ReceiveLoopAsync();
            }
            catch
            {

            }
        }

        private async Task ReceiveLoopAsync()
        {
            byte[] headerBuffer = new byte[PacketHeader.HEADER_SIZE];
            try
            {
                while (true)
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

                    await PacketRouter.SwitchPacketAsync(header, bodyBuffer);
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

        private void Disconnect()
        {
            _client.Close();
            _stream.Close();
        }
    }
}
