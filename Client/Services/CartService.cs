using Shared.DTOs.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using Shared.DTOs.Orders;

namespace Client.Services
{
    public class CartService
    {
        private static CartService? _instance;
        public static CartService Instance => _instance ??= new CartService();

        private readonly List<OrderItemDto> _items = new();
        public const decimal DefaultShippingFee = 30000m;

        public event Action? CartChanged;
        public IReadOnlyList<OrderItemDto> Items => _items.AsReadOnly();
        public int TotalQuantity => _items.Sum(x => x.Quantity);
        public decimal TotalAmount => GetSubTotal();

        public void AddItem(ProductDto product, int quantity = 1)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            AddItem(product.Id, product.Name, product.Price, quantity);
        }

        public void AddItem(Guid productId, string productName, decimal unitPrice, int quantity = 1, string? imagePath = null)
        {
            if (quantity <= 0)
                throw new ArgumentException("Số lượng phải lớn hơn 0.");

            var existingItem = _items.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItemDto
                {
                    ProductId = productId,
                    ProductName = productName,
                    ImagePath = imagePath,
                    UnitPrice = unitPrice,
                    Quantity = quantity
                });
            }

            CartChanged?.Invoke();
        }

        public bool UpdateQuantity(Guid productId, int newQuantity)
        {
            if (newQuantity <= 0) return false;

            var item = _items.FirstOrDefault(x => x.ProductId == productId);
            if (item == null) return false;

            item.Quantity = newQuantity;
            CartChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(Guid productId)
            {
            var item = _items.FirstOrDefault(x => x.ProductId == productId);
            if (item == null) return false;

            _items.Remove(item);
            CartChanged?.Invoke();
            return true;
        }

        public void Clear()
        {
            _items.Clear();
            CartChanged?.Invoke();
        }

        public decimal GetSubTotal() => _items.Sum(x => x.SubTotal);

        public decimal GetShippingFee() => _items.Count > 0 ? DefaultShippingFee : 0m;

        public decimal GetGrandTotal() => GetSubTotal() + GetShippingFee();
    }
}