using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Models
{
    public enum OrderStatus
    {
        Pending = 0,      // Chờ xác nhận
        Confirmed = 1,    // Đã xác nhận
        Delivering = 2,   // Đang giao
        Completed = 3,    // Hoàn thành
        Cancelled = 4     // Đã hủy
    }
}
