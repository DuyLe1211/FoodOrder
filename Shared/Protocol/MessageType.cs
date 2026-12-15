using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Protocol
{
    public enum MessageType : short
    {
        EVT_MenuUpdated = 8001,
        EVT_OrderUpdated = 8002,
        C2S_LoginRequest = 1001,
        C2S_RegisterRequest = 1002,
        S2C_LoginResponse = 2001,
        S2C_RegisterResponse = 2002,
        C2S_ForgotPasswordRequest = 1003,
        C2S_ResetPasswordRequest = 1004,
        S2C_ForgotPasswordResponse = 2003,
        S2C_ResetPasswordResponse = 2004,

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

        // Admin Order & Menu Management
        C2S_GetAdminOrdersRequest = 1601,
        S2C_GetAdminOrdersResponse = 2601,
        C2S_UpdateOrderStatusRequest = 1602,
        S2C_UpdateOrderStatusResponse = 2602,
        C2S_GetAdminProductsRequest = 1603,
        S2C_GetAdminProductsResponse = 2603,
        C2S_AddProductRequest = 1604,
        S2C_AddProductResponse = 2604,
        C2S_UpdateProductRequest = 1605,
        S2C_UpdateProductResponse = 2605,
        C2S_DeleteProductRequest = 1606,
        S2C_DeleteProductResponse = 2606,
        C2S_ForgotPasswordRequest = 1003,
        C2S_ResetPasswordRequest = 1004,
        S2C_ForgotPasswordResponse = 2003,
        S2C_ResetPasswordResponse = 2004,
    }
}