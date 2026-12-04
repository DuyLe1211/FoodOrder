    using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.DTOs.Menu
{
    public class GetMenuResponsePayload
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<ProductDto> Products { get; set; } = new List<ProductDto>();
    }
}
