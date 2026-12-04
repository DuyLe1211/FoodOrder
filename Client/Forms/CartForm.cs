using Client.Controls;
using Client.Network;
using Client.Services;
using Shared.DTOs.Orders;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class CartForm : Form
    {
        private readonly CartService _cartService;
        private readonly OrderService? _orderService;
        private readonly Guid? _currentUserId;

        private readonly (Guid Id, string Name, decimal Price)[] _sampleFoods =
        {
            (Guid.Parse("11111111-1111-1111-1111-111111111111"), "Cơm tấm sườn bì chả", 100000m),
            (Guid.Parse("22222222-2222-2222-2222-222222222222"), "Phở bò đặc biệt", 150000m),
            (Guid.Parse("33333333-3333-3333-3333-333333333333"), "Trà đào cam sả", 35000m)
        };
        private int _sampleIndex = 0;

        // Bảng màu ấm Brewly: Latte, Caramel, Mocha, Espresso
        private static readonly (Color Start, Color End, Color Text)[] MonogramPalettes =
        {
            (Color.FromArgb(239, 230, 218), Color.FromArgb(226, 211, 192), Color.FromArgb(74, 44, 29)),
            (Color.FromArgb(232, 221, 208), Color.FromArgb(216, 197, 176), Color.FromArgb(62, 36, 23)),
            (Color.FromArgb(242, 229, 215), Color.FromArgb(229, 206, 182), Color.FromArgb(107, 63, 36)),
            (Color.FromArgb(234, 228, 220), Color.FromArgb(218, 208, 195), Color.FromArgb(44, 24, 16))
        };

        public CartForm() : this(CartService.Instance, null, null)
        {
        }

        public CartForm(ClientSocket? clientSocket, Guid? currentUserId = null)
            : this(CartService.Instance, clientSocket != null ? new OrderService(clientSocket) : null, currentUserId)
        {
        }

        public CartForm(CartService cartService, OrderService? orderService, Guid? currentUserId)
        {
            InitializeComponent();
            _cartService = cartService;
            _orderService = orderService;
            _currentUserId = currentUserId;
            _cartService.CartChanged += RenderCartItems;
        }

        private void CartForm_Load(object? sender, EventArgs e)
        {
            btnAddSample.Visible = false;
            UpdateCenteredPadding();
            RenderCartItems();

            var workArea = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(
                Math.Min(MinimumSize.Width, Math.Max(400, workArea.Width - 20)),
                Math.Min(MinimumSize.Height, Math.Max(360, workArea.Height - 20)));

            if (Width > workArea.Width - 20 || Height > workArea.Height - 20)
            {
                Size = new Size(
                    Math.Min(Width, workArea.Width - 20),
                    Math.Min(Height, workArea.Height - 20));
                CenterToScreen();
            }

            UpdateCenteredPadding();
            RenderCartItems();
        }

        private void CartForm_Resize(object? sender, EventArgs e)
        {
            UpdateCenteredPadding();
        }

        private void UpdateCenteredPadding()
        {
            float dpiScale = Math.Max(1f, DeviceDpi / 96f);
            int maxContentWidth = (int)(1080 * dpiScale);
            int sidePad = Math.Max((int)(22 * dpiScale), (ClientSize.Width - maxContentWidth) / 2);

            pnlHeader.Padding = new Padding(sidePad, 12, sidePad, 12);
            pnlBody.Padding = new Padding(sidePad, 16, sidePad, 16);
        }

        private void RenderCartItems()
        {
            tblCartItems.SuspendLayout();
            tblCartItems.Controls.Clear();
            tblCartItems.RowStyles.Clear();

            if (_cartService.Items.Count == 0)
            {
                tblCartItems.RowCount = 1;
                tblCartItems.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tblCartItems.Controls.Add(CreateEmptyStatePanel(), 0, 0);
            }
            else
            {
                tblCartItems.RowCount = _cartService.Items.Count;
                for (int i = 0; i < _cartService.Items.Count; i++)
                {
                    tblCartItems.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tblCartItems.Controls.Add(CreateProductRow(_cartService.Items[i], i), 0, i);
                }
            }

            tblCartItems.ResumeLayout(true);

            int totalQty = _cartService.Items.Sum(x => x.Quantity);
            lblProductListTitle.Text = $"MÓN ĂN ĐÃ CHỌN ({totalQty})";
            lblHeaderCountBadge.Text = $"{totalQty} món";
            btnClearCart.Visible = _cartService.Items.Count > 0;

            lblSubTotalTitle.Text = $"Tạm tính ({totalQty} món)";
            lblSubTotalValue.Text = $"{_cartService.GetSubTotal():N0} đ";
            lblShipValue.Text = $"{_cartService.GetShippingFee():N0} đ";
            lblGrandTotalValue.Text = $"{_cartService.GetGrandTotal():N0} đ";

            btnCheckout.Enabled = _cartService.Items.Count > 0;
            UpdateCenteredPadding();
        }

        private Control CreateEmptyStatePanel()
        {
            var emptyCard = new RoundedPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                CornerRadius = 14,
                CardBackColor = Color.FromArgb(250, 248, 245),
                BorderColor = Color.FromArgb(228, 221, 211),
                BorderThickness = 1F,
                Padding = new Padding(22, 30, 22, 30),
                Margin = new Padding(0, 4, 0, 4)
            };

            var stack = new BufferedTableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(250, 248, 245),
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 4,
                Margin = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < 4; r++)
            {
                stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            var iconCanvas = new Panel
            {
                Size = new Size(60, 60),
                Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(250, 248, 245),
                Margin = new Padding(0, 0, 0, 12)
            };
            iconCanvas.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var circleRect = new RectangleF(2, 2, 55, 55);
                using var bg = new LinearGradientBrush(
                    circleRect,
                    Color.FromArgb(239, 230, 218),
                    Color.FromArgb(224, 208, 189),
                    LinearGradientMode.ForwardDiagonal);
                pe.Graphics.FillEllipse(bg, circleRect);

                using var pen = new Pen(Color.FromArgb(44, 24, 16), 2.1f)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                pe.Graphics.DrawRoundedRectangle(pen, 18, 24, 24, 20, 4);
                pe.Graphics.DrawArc(pen, 24, 15, 12, 15, 180, 180);
            };

            var lblEmptyTitle = new Label
            {
                Text = "Giỏ hàng của bạn đang trống",
                Font = new Font("Segoe UI", 10.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 22, 16),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 4)
            };

            var lblEmptyHint = new Label
            {
                Text = "Hãy chọn món ngon từ thực đơn để bắt đầu đặt hàng.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(122, 107, 98),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, 14)
            };

            var btnQuickAdd = new RoundedButton
            {
                Text = "+ Thêm món mẫu ngay",
                Visible = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Anchor = AnchorStyles.None,
                PillShape = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                NormalBackColor = Color.FromArgb(44, 24, 16),
                HoverBackColor = Color.FromArgb(68, 39, 27),
                PressedBackColor = Color.FromArgb(28, 15, 10),
                ForeColor = Color.FromArgb(250, 246, 240),
                Padding = new Padding(18, 8, 18, 8),
                MinimumSize = new Size(176, 36),
                Margin = new Padding(0)
            };
            btnQuickAdd.Click += btnAddSample_Click;

            stack.Controls.Add(iconCanvas, 0, 0);
            stack.Controls.Add(lblEmptyTitle, 0, 1);
            stack.Controls.Add(lblEmptyHint, 0, 2);
            stack.Controls.Add(btnQuickAdd, 0, 3);

            emptyCard.Controls.Add(stack);
            return emptyCard;
        }

        private int ScalePx(int px) => (int)Math.Round(px * Math.Max(1f, DeviceDpi / 96f));

        private RoundedPanel CreateProductRow(OrderItemDto item, int index)
        {
            var normalBg = Color.FromArgb(250, 248, 245);
            var hoverBg = Color.FromArgb(245, 239, 231);
            var normalBorder = Color.FromArgb(230, 223, 213);
            var hoverBorder = Color.FromArgb(140, 90, 60);

            var rowCard = new RoundedPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                CornerRadius = 12,
                CardBackColor = normalBg,
                BorderColor = normalBorder,
                BorderThickness = 1F,
                Margin = new Padding(0, 0, 0, ScalePx(9)),
                Padding = new Padding(ScalePx(12), ScalePx(10), ScalePx(12), ScalePx(11))
            };

            var rowTable = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = normalBg,
                ColumnCount = 5,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Cột 0: Ảnh món bo góc hoặc monogram tông Latte/Caramel
            var palette = MonogramPalettes[index % MonogramPalettes.Length];
            var picItem = new RoundedPictureBox
            {
                Size = new Size(ScalePx(50), ScalePx(50)),
                Anchor = AnchorStyles.Left,
                CornerRadius = ScalePx(10),
                AccentStart = palette.Start,
                AccentEnd = palette.End,
                MonogramColor = palette.Text,
                Monogram = GetDishMonogram(item.ProductName),
                Margin = new Padding(0, 0, ScalePx(12), 0)
            };

            if (!string.IsNullOrWhiteSpace(item.ImagePath) && File.Exists(item.ImagePath))
            {
                picItem.ImageLocation = item.ImagePath;
            }

            // Cột 1: Tên món + Đơn giá
            var infoStack = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = normalBg,
                Margin = new Padding(0, ScalePx(4), ScalePx(8), 0),
                Padding = new Padding(0)
            };
            infoStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            infoStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            infoStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblName = new Label
            {
                Text = item.ProductName,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 22, 16),
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = ScalePx(22),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, ScalePx(2))
            };

            var lblPrice = new Label
            {
                Text = $"Đơn giá: {item.UnitPrice:N0} đ",
                Font = new Font("Segoe UI", 8.6F),
                ForeColor = Color.FromArgb(122, 107, 98),
                AutoSize = true,
                Margin = new Padding(0)
            };

            infoStack.Controls.Add(lblName, 0, 0);
            infoStack.Controls.Add(lblPrice, 0, 1);

            // Cột 2: Bộ đếm số lượng đơn giản, gọn gàng
            var qtyFlow = new FlowLayoutPanel
            {
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = normalBg,
                Margin = new Padding(4, 12, 10, 0),
                Padding = new Padding(0)
            };

            var btnMinus = new RoundedButton
            {
                Text = "−",
                Size = new Size(ScalePx(26), ScalePx(26)),
                CornerRadius = ScalePx(6),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                NormalBackColor = Color.FromArgb(239, 234, 226),
                HoverBackColor = Color.FromArgb(226, 217, 204),
                PressedBackColor = Color.FromArgb(212, 200, 184),
                BorderThickness = 0F,
                ForeColor = Color.FromArgb(44, 24, 16),
                Margin = new Padding(0)
            };
            btnMinus.Click += (s, e) =>
            {
                if (item.Quantity > 1)
                {
                    _cartService.UpdateQuantity(item.ProductId, item.Quantity - 1);
                }
                else
                {
                    if (MessageBox.Show($"Xóa \"{item.ProductName}\" khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        _cartService.RemoveItem(item.ProductId);
                }
            };

            var lblQtyVal = new Label
            {
                Text = item.Quantity.ToString(),
                AutoSize = true,
                MinimumSize = new Size(ScalePx(30), ScalePx(26)),
                Padding = new Padding(ScalePx(4), 0, ScalePx(4), 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 22, 16),
                BackColor = normalBg,
                Margin = new Padding(ScalePx(2), 0, ScalePx(2), 0)
            };

            var btnPlus = new RoundedButton
            {
                Text = "+",
                Size = new Size(ScalePx(26), ScalePx(26)),
                CornerRadius = ScalePx(6),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                NormalBackColor = Color.FromArgb(239, 234, 226),
                HoverBackColor = Color.FromArgb(226, 217, 204),
                PressedBackColor = Color.FromArgb(212, 200, 184),
                BorderThickness = 0F,
                ForeColor = Color.FromArgb(44, 24, 16),
                Margin = new Padding(0)
            };
            btnPlus.Click += (s, e) => _cartService.UpdateQuantity(item.ProductId, item.Quantity + 1);

            qtyFlow.Controls.AddRange(new Control[] { btnMinus, lblQtyVal, btnPlus });

            // Cột 3: Thành tiền
            var lblSubTotal = new Label
            {
                Text = $"{item.SubTotal:N0} đ",
                AutoSize = true,
                MinimumSize = new Size(84, 34),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(111, 68, 43),
                BackColor = normalBg,
                Margin = new Padding(2, 8, 8, 0)
            };

            // Cột 4: Nút Xóa
            var btnDelete = new RoundedButton
            {
                Text = "Xóa",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(ScalePx(10), ScalePx(4), ScalePx(10), ScalePx(4)),
                MinimumSize = new Size(ScalePx(50), ScalePx(28)),
                CornerRadius = ScalePx(8),
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 60, 46),
                NormalBackColor = Color.FromArgb(253, 242, 240),
                HoverBackColor = Color.FromArgb(250, 227, 223),
                PressedBackColor = Color.FromArgb(244, 208, 202),
                BorderThickness = 0F,
                Margin = new Padding(0, ScalePx(9), 0, 0)
            };
            btnDelete.Click += (s, e) => _cartService.RemoveItem(item.ProductId);

            rowTable.Controls.Add(picItem, 0, 0);
            rowTable.Controls.Add(infoStack, 1, 0);
            rowTable.Controls.Add(qtyFlow, 2, 0);
            rowTable.Controls.Add(lblSubTotal, 3, 0);
            rowTable.Controls.Add(btnDelete, 4, 0);

            rowCard.Controls.Add(rowTable);

            void ApplyHover(bool hovered)
            {
                var bg = hovered ? hoverBg : normalBg;
                rowCard.CardBackColor = bg;
                rowCard.BorderColor = hovered ? hoverBorder : normalBorder;
                rowTable.BackColor = bg;
                infoStack.BackColor = bg;
                qtyFlow.BackColor = bg;
                lblQtyVal.BackColor = bg;
                lblSubTotal.BackColor = bg;
            }

            void AttachHoverEvents(Control ctrl)
            {
                ctrl.MouseEnter += (_, _) => ApplyHover(true);
                ctrl.MouseLeave += (_, _) =>
                {
                    var localPoint = rowCard.PointToClient(Cursor.Position);
                    if (!rowCard.ClientRectangle.Contains(localPoint))
                    {
                        ApplyHover(false);
                    }
                };
                foreach (Control child in ctrl.Controls)
                {
                    AttachHoverEvents(child);
                }
            }
            AttachHoverEvents(rowCard);

            return rowCard;
        }

        private static string GetDishMonogram(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName)) return "M";

            var words = productName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .ToArray();

            if (words.Length == 1)
                return char.ToUpperInvariant(words[0][0]).ToString();

            return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[1][0])}";
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cartService.Items.Count == 0) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa toàn bộ món trong giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _cartService.Clear();
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cartService.Items.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string receiver = txtReceiver.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string note = txtNote.Text.Trim();

            if (string.IsNullOrEmpty(receiver) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên người nhận, Số điện thoại và Địa chỉ giao hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrEmpty(receiver)) txtReceiver.InnerTextBox.Focus();
                else if (string.IsNullOrEmpty(phone)) txtPhone.InnerTextBox.Focus();
                else txtAddress.InnerTextBox.Focus();
                return;
            }

            var request = new CreateOrderRequestPayload
            {
                UserId = _currentUserId,
                CustomerName = receiver,
                PhoneNumber = phone,
                DeliveryAddress = address,
                Note = note,
                ShippingFee = _cartService.GetShippingFee(),
                Items = _cartService.Items.ToList()
            };

            if (_orderService == null)
            {
                MessageBox.Show("Chưa kết nối Server (Chế độ xem giao diện). Không xóa giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnCheckout.Enabled = false;
            try
            {
                var response = await _orderService.CreateOrderAsync(request);
                if (response == null)
                {
                    MessageBox.Show("Không nhận được phản hồi từ Server (Timeout hoặc mất kết nối).", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (response.Success)
                {
                    _cartService.Clear();
                    MessageBox.Show($"Đặt đơn thành công! Mã đơn: {response.OrderId}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                else
                {
                    MessageBox.Show($"Đặt đơn thất bại: {response.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                btnCheckout.Enabled = _cartService.Items.Count > 0;
            }
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void btnAddSample_Click(object? sender, EventArgs e)
        {
            var sample = _sampleFoods[_sampleIndex % _sampleFoods.Length];
            _sampleIndex++;
            _cartService.AddItem(sample.Id, sample.Name, sample.Price, 1);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _cartService.CartChanged -= RenderCartItems;
            base.OnFormClosed(e);
        }
    }

    internal static class GraphicsExtensions
    {
        public static void DrawRoundedRectangle(this Graphics graphics, Pen pen, float x, float y, float width, float height, float radius)
        {
            using var path = RoundedPanel.CreateRoundedPath(new RectangleF(x, y, width, height), radius);
            graphics.DrawPath(pen, path);
        }
    }
}
