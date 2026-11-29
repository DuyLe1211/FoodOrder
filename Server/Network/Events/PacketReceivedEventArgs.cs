using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Text;

namespace Server.Network.Events
{
    public class PacketReceivedEventArgs : EventArgs
    {
        public Packet Packet { get; }

        public PacketReceivedEventArgs(Packet packet)
        {
            Packet = packet;
        }
    }
}
