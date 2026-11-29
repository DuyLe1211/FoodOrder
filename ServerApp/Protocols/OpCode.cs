using System;
using System.Collections.Generic;
using System.Text;

namespace ClientApp.Protocols
{
    /// <summary>
    /// Định danh các mã lệnh (Command ID) trong Custom Protocol.
    /// Sử dụng kiểu short (2 bytes) từ -32,768 đến 32,767.
    /// Quy ước: C2S = Client to Server, S2C = Server to Client
    /// </summary>
    public enum OpCode : short
    {
        // --- AUTHENTICATION (100 - 199) ---
        C2S_Login = 101,
        S2C_LoginResult = 102,
        C2S_Register = 103,
        S2C_RegisterResult = 104,

        // --- MENU & PRODUCTS (200 - 299) ---
        C2S_GetMenu = 201,
        S2C_MenuData = 202,

        // --- ORDERS & CHECKOUT (300 - 399) ---
        C2S_PlaceOrder = 301,
        S2C_PlaceOrderResult = 302,

        // --- REAL-TIME NOTIFICATIONS / PUSH (400 - 499) ---
        S2C_OrderStatusUpdated = 401, // Server push cho Customer khi Shipper cập nhật trạng thái
        S2C_NewOrderNotification = 402 // Server push cho Shipper khi có đơn mới
    }
}
