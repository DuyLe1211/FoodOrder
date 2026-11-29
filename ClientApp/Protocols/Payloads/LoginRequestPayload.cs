using System;
using System.Collections.Generic;
using System.Text;

namespace ClientApp.Protocols.Payloads
{
    public class LoginRequestPayload
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
