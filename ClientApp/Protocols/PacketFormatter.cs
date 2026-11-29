using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ClientApp.Protocols
{
    internal class PacketFormatter
    {
        public static PacketHeader ReadHeader (byte[] headerBytes)
        {
            if (headerBytes == null || headerBytes.Length < PacketHeader.HEADER_SIZE)
            {
                throw new ArgumentException($"Mảng byte Header không hợp lệ hoặc không đủ {PacketHeader.HEADER_SIZE} bytes.");
            }

            short opCodeValue = BitConverter.ToInt16(headerBytes, 0);
            int bodyLength = BitConverter.ToInt32(headerBytes, 2);

            return new PacketHeader
            {
                CommandId = (OpCode)opCodeValue,
                BodyLength = bodyLength
            };
        }

        public static byte[] Pack<T>(OpCode opCode, T payload)
        {
            byte[] bodyBytes;

            if (payload == null) 
            { 
                bodyBytes = Array.Empty<byte>();
            }
            else
            {
                string jsonBody = JsonSerializer.Serialize(payload);
                bodyBytes = Encoding.UTF8.GetBytes(jsonBody);
            }

            byte[] packetBytes = new byte[PacketHeader.HEADER_SIZE + bodyBytes.Length];

            Buffer.BlockCopy(BitConverter.GetBytes((short)opCode), 0, packetBytes, 0, 2);
            Buffer.BlockCopy(BitConverter.GetBytes(bodyBytes.Length), 0, packetBytes, 2, 4);

            if (bodyBytes.Length > 0)
            {
                Buffer.BlockCopy(bodyBytes, 0, packetBytes, PacketHeader.HEADER_SIZE, bodyBytes.Length);
            }

            return packetBytes;
        }
    }
}
