using System;
using System.Collections.Generic;
using System.Text;

namespace ClientApp.Protocols.Payloads
{
    public class LoginResponsePayload
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Role { get; set; } // "Customer", "Admin", hoặc "Shipper"
        public string FullName { get; set; }
        public int UserId { get; set; }
    }
}
