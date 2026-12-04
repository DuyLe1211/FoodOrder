using Shared.DTOs.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace Client.Services
{
    public class CartService
    {
        private readonly List<CartItem> _items = new List<CartItem>();

        public IReadOnlyList<CartItem> Items => _items;
        public int TotalQuantity => _items.Sum(i => i.Quantity);
        public decimal TotalAmount => _items.Sum(i => i.SubTotal);

        public void AddItem(ProductDto product, int quantity)
        {
            if (quantity <= 0) return;

            var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem
                {
                    Product = product,
                    Quantity = quantity
                });
            }
        }

        public void UpdateQuantity(Guid productId, int quantity)
        {
            var existing = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (existing == null) return;

            if (quantity <= 0)
            {
                _items.Remove(existing);
            }
            else
            {
                existing.Quantity = quantity;
            }
        }

        public void RemoveItem(Guid productId)
        {
            var existing = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (existing != null)
            {
                _items.Remove(existing);
            }
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}