using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public class User
    {
        public Guid? Id { get; set; } = null;
        public string Name { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHashed { get; set; } = "";
        public string Salt { get; set; } = "";
        public int? Role { get; set; } = null;
    }
}
