using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Auth
{
    public class LogInRequestPayload
    {
        public string PhoneNumber { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
