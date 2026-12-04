using Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Auth
{
    public class RegisterResponsePayload
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = "";
    }
}
