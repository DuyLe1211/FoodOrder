using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Protocol
{
    public enum MessageType : short
    {
        C2S_LoginRequest = 1001,
        S2C_LoginResponse = 2001,

        ERR_ConnectionClosed = 9001
    }
}
