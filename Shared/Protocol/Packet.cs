using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Shared.Protocol
{
    public class Packet
    {
        public MessageType Type;
        public int BodyLength;
        public byte[]? BodyBytes;
        public Packet(MessageType type)
        {
            Type = type;
            BodyLength = -1;
            BodyBytes = null;
        }
        public Packet(MessageType type, int bodyLength, byte[]? bodyBytes) 
        {
            Type = type;
            BodyLength = bodyLength;
            BodyBytes  = bodyBytes;
        }

        public static byte[] Pack<T>(MessageType type, T payload)
        {

            var json = JsonSerializer.Serialize(payload);
            var bodyBytes = Encoding.UTF8.GetBytes(json);
            int bodyLength = bodyBytes.Length;

            var packetBytes = new byte[6 + bodyLength];

            var bodyLengthBytes = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(bodyLengthBytes, bodyLength);

            var typeBytes = new byte[2];
            BinaryPrimitives.WriteInt16LittleEndian(typeBytes, (short)type);

            Buffer.BlockCopy(typeBytes, 0, packetBytes, 0, 2);
            Buffer.BlockCopy(bodyLengthBytes, 0, packetBytes, 2, 4);
            Buffer.BlockCopy(bodyBytes, 0, packetBytes, 6, bodyLength);

            return packetBytes;
        }

        public static byte[] Pack(MessageType type)
        {
            int bodyLength = 0;

            var packetBytes = new byte[6];

            var bodyLengthBytes = new byte[4];
            BinaryPrimitives.WriteInt32LittleEndian(bodyLengthBytes, bodyLength);

            var typeBytes = new byte[2];
            BinaryPrimitives.WriteInt16LittleEndian(typeBytes, (short)type);

            Buffer.BlockCopy(typeBytes, 0, packetBytes, 0, 2);
            Buffer.BlockCopy(bodyLengthBytes, 0, packetBytes, 2, 4);

            return packetBytes;
        }

        public static T? Unpack<T>(byte[] bodyBytes)
        {
            if (bodyBytes == null) return default;
            var json = Encoding.UTF8.GetString(bodyBytes);
            var payload = JsonSerializer.Deserialize<T>(json);
            return payload;
        }
    }
}
