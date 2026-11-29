using Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Auth
{
    public class LogInResponsePayload
    {
        public bool Success { get; set; } = false;
        public string Message { get; set; } = "";
        public User? User { get; set; } = null;
    }
}
