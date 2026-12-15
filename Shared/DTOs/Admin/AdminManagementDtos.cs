using System;
using System.Collections.Generic;

namespace Shared.DTOs.Admin
{
    public class AdminOrderDto
    {
        public Guid Id { get; set; }
        public string CustomerInfo { get; set; } = string.Empty;
        public string ShippingAddress { get; set; } = string.Empty;
        public string ItemsSummary { get; set; } = string.Empty;
        public int Status { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class GetAdminOrdersResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<AdminOrderDto> Orders { get; set; } = new();
    }

    public class UpdateOrderStatusRequestPayload
    {
        public Guid OrderId { get; set; }
        public int CurrentStatus { get; set; }
        public int NewStatus { get; set; }
        public string? AdminNote { get; set; }
    }

    public class AdminProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }

    public class GetAdminProductsResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<AdminProductDto> Products { get; set; } = new();
    }

    public class SaveProductRequestPayload
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }

    public class DeleteProductRequestPayload
    {
        public Guid Id { get; set; }
    }

    public class AdminCustomerDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class GetAdminCustomersResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<AdminCustomerDto> Customers { get; set; } = new();
    }

    public class AdminActionResponsePayload
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}