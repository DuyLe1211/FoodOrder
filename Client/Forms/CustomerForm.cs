using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Client.Controls;
using Client.Network;
using Client.Services;
using Shared.DTOs.Menu;
using Shared.DTOs.Orders;
using Shared.Models;

namespace Client.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly ClientSocket _clientSocket;
        private readonly MenuService _menuService;
        private readonly CartService _cartService;
        private readonly OrderService _orderService;
        private readonly AuthService _authSevice;
        private readonly User _currentUser;

        private bool _isOrdersExpanded = true;
        private readonly int _orderPanelExpandedHeight;

        public CustomerForm(ClientSocket clientSocket, User currentUser, string userName = "Khách hàng")
        {
            InitializeComponent();

            _clientSocket = clientSocket;
            _menuService = new MenuService(_clientSocket);
            _cartService = new CartService();
            _orderService = new OrderService(_clientSocket);
            _authSevice = new AuthService();
            _currentUser = currentUser;
            _clientSocket.MenuUpdated += OnMenuUpdated;
            _clientSocket.OrderUpdated += OnOrderUpdated;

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
        private void OnMenuUpdated()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(async () => await LoadMenuAsync());
        }
        private void OnOrderUpdated()
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(async () => await LoadOrdersAsync());
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            // Hủy đăng ký để ClientSocket không gọi vào form đã đóng (đăng xuất)
            _clientSocket.MenuUpdated -= OnMenuUpdated;
            _clientSocket.OrderUpdated -= OnOrderUpdated;
            base.OnFormClosed(e);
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

            var response = await _orderService.GetMyOrdersAsync(_currentUser.Id);
            if (response == null || !response.Success) return;

            foreach (var order in response.Orders)
            {
                var row = new OrderRowControl(order);
                row.OrderClicked += OpenOrderDetail;
                flpList.Controls.Add(row);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            UpdateCenteredPadding();
            base.OnLoad(e);
        }

        private void CustomerForm_Resize(object? sender, EventArgs e)
        {
            UpdateCenteredPadding();
        }

        // Giữ nội dung ở giữa form với chiều rộng tối đa ~1080px khi phóng to (giống CartForm).
        private void UpdateCenteredPadding()
        {
            float dpiScale = Math.Max(1f, DeviceDpi / 96f);
            int maxContentWidth = (int)(1080 * dpiScale);
            int sidePad = Math.Max((int)(22 * dpiScale), (ClientSize.Width - maxContentWidth) / 2);

            pnlHeader.Padding = new Padding(sidePad, 12, sidePad, 12);
            pnlBody.Padding = new Padding(sidePad, 16, sidePad, 16);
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
            using var cartForm = new CartForm(_cartService, _orderService, _currentUser.Id);
            cartForm.ShowDialog();
            UpdateCartBadge();
            _ = LoadOrdersAsync();
        }

        private void OpenOrderDetail(OrderSummaryDto order)
        {
            using var detailForm = new OrderDetailForm(_clientSocket, order.Id);
            detailForm.ShowDialog();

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

            Hide();
            var loginForm = new LogInForm(_clientSocket, _authSevice);
            loginForm.FormClosed += (s, args) => Close();
            loginForm.Show();

            Close();
        }

        private void picboxUser_Click(object sender, EventArgs e)
        {
            Hide();
            try
            {
                using var infoForm = new CustomerInfoForm(_clientSocket, _currentUser);
                infoForm.ShowDialog(this);
            }
            finally
            {
                if (!IsDisposed) Show();
            }
        }
    }
}