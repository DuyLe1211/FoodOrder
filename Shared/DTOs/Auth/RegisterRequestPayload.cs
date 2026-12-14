using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Auth
{
    public class RegisterRequestPayload
    {
        public string PhoneNumber { get; set; } = "";
        public string Password { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
