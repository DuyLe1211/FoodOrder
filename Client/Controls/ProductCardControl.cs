using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Shared.DTOs.Menu;

namespace Client.Controls
{
    public partial class ProductCardControl : UserControl
    {
        private readonly ProductDto _product;
        public event Action<ProductDto, int>? AddClicked;

        public ProductCardControl(ProductDto product)
        {
            InitializeComponent();
            _product = product;

            lblName.Text = product.Name;
            lblPrice.Text = $"{product.Price:N0} VNĐ";
            btnAdd.Click += BtnAdd_Click;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            btnAdd.Enabled = false;
            btnAdd.Text = "Đang thêm...";
            try
            {
                int quantity = (int)nudQuantity.Value;
                AddClicked?.Invoke(_product, quantity);
                nudQuantity.Value = 1;
                await Task.Delay(150);
            }
            finally
            {
                btnAdd.Text = "+  THÊM";
                btnAdd.Enabled = true;
            }
        }
    }
}