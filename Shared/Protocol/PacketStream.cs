using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;

namespace Shared.Protocol
{
    public static class PacketStream
    {
        public async static Task<Packet> ReadPacketAsync(NetworkStream stream)
        {
            MessageType type;
            int bodyLength;

            (type, bodyLength) = await ReadHeaderAsync(stream);

            if (bodyLength == -1) return new Packet(MessageType.ERR_ConnectionClosed);

            var bodyBytes = new byte[bodyLength];

            if (await ReadExactAsync(stream, bodyBytes, bodyLength) == -1) return new Packet(MessageType.ERR_ConnectionClosed);

            return new Packet(type, bodyLength, bodyBytes);
        }

        private async static Task<(MessageType, int)> ReadHeaderAsync(NetworkStream stream)
        {
            MessageType type = MessageType.ERR_ConnectionClosed;
            int bodyLength = -1;

            var typeBytes = new byte[2];
            var bodyLengthBytes = new byte[4];

            if (await ReadExactAsync(stream, typeBytes, 2) == -1 || await ReadExactAsync(stream, bodyLengthBytes, 4) == -1)
            {
                return (type, bodyLength);
            }

            type = (MessageType)BinaryPrimitives.ReadInt16LittleEndian(typeBytes);
            bodyLength = BinaryPrimitives.ReadInt32LittleEndian(bodyLengthBytes);

            return (type, bodyLength);
        }

        private async static Task<int> ReadExactAsync(NetworkStream stream, byte[] buffer, int size)
        {
            int totalBytesRead = 0;

            while (totalBytesRead < size)
            {
                int bytesRead = await stream.ReadAsync(buffer, totalBytesRead, size - totalBytesRead);
                if (bytesRead == 0) return -1;

                totalBytesRead += bytesRead;
            }

            return totalBytesRead;
        }

        public async static Task<bool> WriteAsync(NetworkStream stream, byte[] packetBytes)
        {
            try
            {
                await stream.WriteAsync(packetBytes, 0, packetBytes.Length);

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
