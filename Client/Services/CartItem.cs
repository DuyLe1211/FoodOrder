using Shared.DTOs.Menu;

namespace Client.Services
{
    public class CartItem
    {
        public ProductDto Product { get; set; } = new ProductDto();
        public int Quantity { get; set; }
        public decimal SubTotal => Product.Price * Quantity;
    }
}