using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Protocol
{
    public enum MessageType : short
    {
        C2S_LoginRequest = 1001,
        C2S_RegisterRequest = 1002,
        S2C_LoginResponse = 2001,
        S2C_RegisterResponse = 2002,

        // Menu----------------------------------------
        C2S_GetMenuRequest = 1101,
        S2C_GetMenuResponse = 2101,
        C2S_GetOrdersRequest = 1102,
        S2C_GetOrdersResponse = 2102,
        //--------------------------------------------

        ERR_ConnectionClosed = 9001,
        

        // CartForm 
        C2S_CreateOrderRequest = 1201,
        S2C_CreateOrderResponse = 2201,

        // OrderDetailForm 
        C2S_GetOrderDetailRequest = 1501,
        S2C_GetOrderDetailResponse = 2501,
    }
}
