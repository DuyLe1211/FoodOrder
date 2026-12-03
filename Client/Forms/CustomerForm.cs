using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Client.Controls;
using Client.Network;
using Client.Services;
using Shared.DTOs.Menu;
using Shared.DTOs.Orders;

namespace Client.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly ClientSocket _clientSocket;
        private readonly MenuService _menuService;
        private readonly CartService _cartService;
        private readonly OrderService _orderService;

        private bool _isOrdersExpanded = true;
        private readonly int _orderPanelExpandedHeight;

        public CustomerForm(ClientSocket clientSocket, string userName = "Khách hàng")
        {
            InitializeComponent();

            _clientSocket = clientSocket;
            _menuService = new MenuService(_clientSocket);
            _cartService = new CartService();
            _orderService = new OrderService(_clientSocket);

            _orderPanelExpandedHeight = pnlOrder.Height;
            lblUserName.Text = userName;
            UpdateCartBadge();

            Load += CustomerForm_Load;
            btnDangXuat.Click += BtnDangXuat_Click;
            picboxCart.Click += OpenCart_Click;
            lblCartCount.Click += OpenCart_Click;
            btnX.Click += BtnX_Click;
        }

        private async void CustomerForm_Load(object? sender, EventArgs e)
        {
            await LoadMenuAsync();
            await LoadOrdersAsync();
        }

        private async Task LoadMenuAsync()
        {
            flpFoodList.Controls.Clear();

            var response = await _menuService.GetMenuAsync();
            if (response == null || !response.Success)
            {
                MessageBox.Show(
                    response?.Message ?? "Không thể tải thực đơn từ máy chủ.",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            foreach (var product in response.Products)
            {
                var card = new ProductCardControl(product);
                card.AddClicked += OnAddProductToCart;
                flpFoodList.Controls.Add(card);
            }
        }

        private void OnAddProductToCart(ProductDto product, int quantity)
        {
            _cartService.AddItem(product, quantity);
            UpdateCartBadge();
            MessageBox.Show(
                $"Đã thêm {quantity} x {product.Name} vào giỏ hàng.",
                "Thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateCartBadge()
        {
            lblCartCount.Text = _cartService.TotalQuantity.ToString();
        }

        private async Task LoadOrdersAsync()
        {
            flpList.Controls.Clear();

            var response = await _orderService.GetMyOrdersAsync();
            if (response == null || !response.Success) return;

            foreach (var order in response.Orders)
            {
                var row = new OrderRowControl(order);
                row.OrderClicked += OpenOrderDetail;
                flpList.Controls.Add(row);
            }
        }

        private void BtnX_Click(object? sender, EventArgs e)
        {
            _isOrdersExpanded = !_isOrdersExpanded;
            flpList.Visible = _isOrdersExpanded;
            pnlOrder.Height = _isOrdersExpanded ? _orderPanelExpandedHeight : pnlOrderHeader.Height;
            btnX.Text = _isOrdersExpanded ? "X" : "▲";
        }

        private void OpenCart_Click(object? sender, EventArgs e)
        {
            // TODO: Mở comment khi nhóm có CartForm
            // using var cartForm = new CartForm(_clientSocket, _cartService);
            // cartForm.ShowDialog();
            // UpdateCartBadge();
            // _ = LoadOrdersAsync();

            MessageBox.Show(
                $"Giỏ hàng hiện có {_cartService.TotalQuantity} món (Tạm tính: {_cartService.TotalAmount:N0} VNĐ).",
                "Giỏ hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenOrderDetail(OrderSummaryDto order)
        {
            // TODO: Mở comment khi nhóm có OrderDetailForm
            // using var detailForm = new OrderDetailForm(_clientSocket, order.Id);
            // detailForm.ShowDialog();

            MessageBox.Show(
                $"Mã đơn: {order.Id}\nTổng tiền: {order.TotalAmount:N0} VNĐ",
                "Chi tiết đơn hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnDangXuat_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _cartService.Clear();

            // TODO: Khi ghép với LogInForm, mở comment khối dưới (tùy cách nhóm mở form):
            // Hide();
            // var loginForm = new LogInForm(_clientSocket);
            // loginForm.FormClosed += (s, args) => Close();
            // loginForm.Show();

            Close();
        }
    }
}