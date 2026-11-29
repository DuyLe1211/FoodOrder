using System.Reflection.Emit;
using ClientApp.Protocols;

using OpCode = ClientApp.Protocols.OpCode;

namespace ClientApp.Network
{
    public class PacketReceivedEventArgs : EventArgs
    {
        public OpCode CommandId { get; }
        public byte[] BodyData { get; }

        public PacketReceivedEventArgs(OpCode commandId, byte[] bodyData)
        {
            CommandId = commandId;
            BodyData = bodyData;
        }
    }
}
