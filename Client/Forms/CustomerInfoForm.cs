using Client.Controls;
using Client.Network;
using Client.Services;
using Shared.DTOs.Orders;
using Shared.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class CustomerInfoForm : Form
    {
        private readonly User? _user;
        private readonly ClientSocket? _clientSocket;
        private readonly CustomerService? _customerService;
        private readonly CancellationTokenSource _loadCts = new();
        private bool _isLoadingOrders;

        // Bảng màu ấm Brewly: Latte, Caramel, Mocha, Espresso
        private static readonly (Color Start, Color End, Color Text)[] MonogramPalettes =
        {
            (Color.FromArgb(239, 230, 218), Color.FromArgb(226, 211, 192), Color.FromArgb(74, 44, 29)),
            (Color.FromArgb(232, 221, 208), Color.FromArgb(216, 197, 176), Color.FromArgb(62, 36, 23)),
            (Color.FromArgb(242, 229, 215), Color.FromArgb(229, 206, 182), Color.FromArgb(107, 63, 36)),
            (Color.FromArgb(234, 228, 220), Color.FromArgb(218, 208, 195), Color.FromArgb(44, 24, 16))
        };

        public CustomerInfoForm() : this((User?)null, null, null)
        {
        }

        public CustomerInfoForm(User? user) : this(user, null, null)
        {
        }

        public CustomerInfoForm(ClientSocket? clientSocket, User? user)
            : this(user, clientSocket, clientSocket != null ? new CustomerService(clientSocket) : null)
        {
        }

        public CustomerInfoForm(User? user, ClientSocket? clientSocket)
            : this(user, clientSocket, clientSocket != null ? new CustomerService(clientSocket) : null)
        {
        }

        public CustomerInfoForm(User? user, ClientSocket? clientSocket, CustomerService? customerService)
        {
            InitializeComponent();
            _user = user;
            _clientSocket = clientSocket;
            _customerService = customerService ?? (clientSocket != null ? new CustomerService(clientSocket) : null);

            ConfigureReadOnlyField(txtFullName);
            ConfigureReadOnlyField(txtPhone);
            ConfigureReadOnlyField(txtEmail);
            ConfigureReadOnlyField(txtUserId);

            if (_clientSocket != null)
            {
                _clientSocket.OrderUpdated += OnServerOrderUpdated;
            }
        }

        private static void ConfigureReadOnlyField(ModernInputBox inputBox)
        {
            inputBox.InnerTextBox.ReadOnly = true;
            inputBox.InnerTextBox.BackColor = inputBox.CardBackColor;
            inputBox.Cursor = Cursors.Default;
            inputBox.InnerTextBox.Cursor = Cursors.IBeam;
        }

        private int ScalePx(int px) => (int)Math.Round(px * Math.Max(1f, DeviceDpi / 96f));

        private async void CustomerInfoForm_Load(object? sender, EventArgs e)
        {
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
            BindUserInfo();
            UpdateSummary(Array.Empty<OrderSummaryDto>());

            await LoadOrderHistoryAsync();
        }

        private void CustomerInfoForm_Resize(object? sender, EventArgs e)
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

        private void BindUserInfo()
        {
            string name = _user?.Name?.Trim() ?? string.Empty;
            string phone = _user?.PhoneNumber?.Trim() ?? string.Empty;
            string email = _user?.Email?.Trim() ?? string.Empty;
            string userId = (_user?.Id.HasValue == true && _user.Id.Value != Guid.Empty)
                ? _user.Id.Value.ToString()
                : string.Empty;

            lblProfileName.Text = string.IsNullOrEmpty(name) ? "Khách hàng" : name;
            picAvatar.Monogram = GetUserMonogram(name);

            lblRoleBadge.Text = _user?.Role switch
            {
                0 => "Quản trị viên",
                2 => "Nhân viên",
                _ => "Khách hàng"
            };

            lblHeaderSubTitle.Text = string.IsNullOrEmpty(name)
                ? "Xem hồ sơ tài khoản và lịch sử đặt hàng"
                : $"Hồ sơ tài khoản và lịch sử đặt hàng của {name}";

            txtFullName.Text = name;
            txtPhone.Text = phone;
            txtEmail.Text = email;
            txtUserId.Text = userId;
        }

        private async Task LoadOrderHistoryAsync()
        {
            if (_isLoadingOrders) return;

            if (_customerService == null)
            {
                btnRefreshOrders.Enabled = false;
                UpdateSummary(Array.Empty<OrderSummaryDto>());
                RenderStateCard(
                    "Chế độ xem giao diện (chưa kết nối máy chủ)",
                    string.Empty,
                    showRetry: false);
                return;
            }

            if (_clientSocket != null && _clientSocket.GetStream() == null)
            {
                btnRefreshOrders.Enabled = true;
                UpdateSummary(Array.Empty<OrderSummaryDto>());
                RenderStateCard(
                    "Chưa kết nối tới máy chủ",
                    "Không thể gửi gói tin C2S_GetOrdersRequest lúc này. Vui lòng kiểm tra kết nối và thử lại.",
                    showRetry: true);
                return;
            }

            _isLoadingOrders = true;
            btnRefreshOrders.Enabled = false;
            btnRefreshOrders.Text = "Đang tải...";
            RenderStateCard(
                "Đang tải lịch sử đặt hàng...",
                "Đang lấy danh sách đơn hàng từ máy chủ, vui lòng chờ trong giây lát.",
                showRetry: false);

            try
            {
                var response = await _customerService.GetOrdersByUserAsync(_user?.Id, _loadCts.Token);
                if (IsDisposed || Disposing) return;

                if (response == null)
                {
                    UpdateSummary(Array.Empty<OrderSummaryDto>());
                    RenderStateCard(
                        "Không nhận được phản hồi từ máy chủ",
                        "Yêu cầu lấy lịch sử đơn hàng đã hết thời gian chờ hoặc mất kết nối.",
                        showRetry: true);
                    return;
                }

                if (!response.Success)
                {
                    UpdateSummary(Array.Empty<OrderSummaryDto>());
                    RenderStateCard(
                        "Không tải được lịch sử đặt hàng",
                        string.IsNullOrWhiteSpace(response.Message)
                            ? "Máy chủ trả về trạng thái không thành công."
                            : response.Message!,
                        showRetry: true);
                    return;
                }

                var orders = (response.Orders ?? new List<OrderSummaryDto>())
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                RenderOrders(orders);
                UpdateSummary(orders);
            }
            finally
            {
                _isLoadingOrders = false;
                if (!IsDisposed && !Disposing)
                {
                    btnRefreshOrders.Enabled = _customerService != null;
                    btnRefreshOrders.Text = "↻ Làm mới";
                    UpdateCenteredPadding();
                }
            }
        }

        private void RenderOrders(List<OrderSummaryDto> orders)
        {
            tblOrders.SuspendLayout();
            tblOrders.Controls.Clear();
            tblOrders.RowStyles.Clear();

            if (orders.Count == 0)
            {
                tblOrders.RowCount = 1;
                tblOrders.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                tblOrders.Controls.Add(
                    CreateStatePanel(
                        "Chưa có đơn hàng nào",
                        "Khách hàng này chưa thực hiện đơn đặt hàng nào trên hệ thống.",
                        showRetry: false),
                    0,
                    0);
            }
            else
            {
                tblOrders.RowCount = orders.Count;
                for (int i = 0; i < orders.Count; i++)
                {
                    tblOrders.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tblOrders.Controls.Add(CreateOrderRow(orders[i], i), 0, i);
                }
            }

            tblOrders.ResumeLayout(true);
        }

        private void RenderStateCard(string title, string hint, bool showRetry)
        {
            tblOrders.SuspendLayout();
            tblOrders.Controls.Clear();
            tblOrders.RowStyles.Clear();
            tblOrders.RowCount = 1;
            tblOrders.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblOrders.Controls.Add(CreateStatePanel(title, hint, showRetry), 0, 0);
            tblOrders.ResumeLayout(true);
        }

        private Control CreateStatePanel(string title, string hint, bool showRetry)
        {
            var card = new RoundedPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                CornerRadius = 14,
                CardBackColor = Color.FromArgb(250, 248, 245),
                BorderColor = Color.FromArgb(228, 221, 211),
                BorderThickness = 1F,
                Padding = new Padding(22, 28, 22, 28),
                Margin = new Padding(0, 4, 0, 4)
            };

            bool hasHint = !string.IsNullOrWhiteSpace(hint);
            int rowCount = 2 + (hasHint ? 1 : 0) + (showRetry ? 1 : 0);

            var stack = new BufferedTableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.FromArgb(250, 248, 245),
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = rowCount,
                Margin = new Padding(0)
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int r = 0; r < stack.RowCount; r++)
            {
                stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            var iconCanvas = new Panel
            {
                Size = new Size(ScalePx(60), ScalePx(60)),
                Anchor = AnchorStyles.None,
                BackColor = Color.FromArgb(250, 248, 245),
                Margin = new Padding(0, 0, 0, 12)
            };
            iconCanvas.Paint += (_, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var circleRect = new RectangleF(2, 2, iconCanvas.Width - 5, iconCanvas.Height - 5);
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
                float cx = iconCanvas.Width / 2f;
                float cy = iconCanvas.Height / 2f;
                using var docPath = RoundedPanel.CreateRoundedPath(new RectangleF(cx - 10, cy - 12, 20, 24), 4);
                pe.Graphics.DrawPath(pen, docPath);
                pe.Graphics.DrawLine(pen, cx - 5, cy - 4, cx + 5, cy - 4);
                pe.Graphics.DrawLine(pen, cx - 5, cy + 1, cx + 5, cy + 1);
                pe.Graphics.DrawLine(pen, cx - 5, cy + 6, cx + 2, cy + 6);
            };

            var lblStateTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 22, 16),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 0, (hasHint || showRetry) ? 4 : 0)
            };

            stack.Controls.Add(iconCanvas, 0, 0);
            stack.Controls.Add(lblStateTitle, 0, 1);

            int nextRow = 2;
            if (hasHint)
            {
                var lblStateHint = new Label
                {
                    Text = hint,
                    Font = new Font("Segoe UI", 9F),
                    ForeColor = Color.FromArgb(122, 107, 98),
                    AutoSize = true,
                    MaximumSize = new Size(ScalePx(420), 0),
                    Anchor = AnchorStyles.None,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(0, 0, 0, showRetry ? 14 : 0)
                };
                stack.Controls.Add(lblStateHint, 0, nextRow);
                nextRow++;
            }

            if (showRetry)
            {
                var btnRetry = new RoundedButton
                {
                    Text = "↻ Thử lại",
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
                    MinimumSize = new Size(136, 36),
                    Margin = new Padding(0, hasHint ? 0 : 10, 0, 0)
                };
                btnRetry.Click += btnRefreshOrders_Click;
                stack.Controls.Add(btnRetry, 0, nextRow);
            }

            card.Controls.Add(stack);
            return card;
        }

        private RoundedPanel CreateOrderRow(OrderSummaryDto order, int index)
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
                Cursor = Cursors.Hand,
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

            // Cột 0: Huy hiệu số thứ tự đơn hàng tông Latte/Caramel
            var palette = MonogramPalettes[index % MonogramPalettes.Length];
            var picOrder = new RoundedPictureBox
            {
                Size = new Size(ScalePx(46), ScalePx(46)),
                Anchor = AnchorStyles.Left,
                CornerRadius = ScalePx(10),
                AccentStart = palette.Start,
                AccentEnd = palette.End,
                MonogramColor = palette.Text,
                Monogram = index < 99 ? $"#{index + 1}" : "ĐH",
                Margin = new Padding(0, 0, ScalePx(12), 0)
            };

            // Cột 1: Mã đơn + Thời gian đặt
            var infoStack = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = normalBg,
                Margin = new Padding(0, ScalePx(2), ScalePx(8), 0),
                Padding = new Padding(0)
            };
            infoStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            infoStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            infoStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            string shortId = order.Id == Guid.Empty
                ? "N/A"
                : order.Id.ToString("N")[..8].ToUpperInvariant();

            var lblOrderCode = new Label
            {
                Text = $"Đơn hàng #{shortId}",
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 22, 16),
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = ScalePx(22),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0, 0, 0, ScalePx(2))
            };

            var lblOrderDate = new Label
            {
                Text = $"Ngày đặt: {order.CreatedAt:dd/MM/yyyy HH:mm}",
                Font = new Font("Segoe UI", 8.6F),
                ForeColor = Color.FromArgb(122, 107, 98),
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = ScalePx(18),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };

            infoStack.Controls.Add(lblOrderCode, 0, 0);
            infoStack.Controls.Add(lblOrderDate, 0, 1);

            // Cột 2: Badge trạng thái
            var (statusBg, statusFg) = GetStatusStyle(order.Status);
            var pnlStatus = new RoundedPanel
            {
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                CornerRadius = ScalePx(8),
                CardBackColor = statusBg,
                BorderThickness = 0F,
                Padding = new Padding(ScalePx(10), ScalePx(4), ScalePx(10), ScalePx(4)),
                Margin = new Padding(ScalePx(4), ScalePx(9), ScalePx(10), 0)
            };

            var lblStatus = new Label
            {
                Text = GetStatusText(order.Status),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.3F, FontStyle.Bold),
                ForeColor = statusFg,
                BackColor = statusBg,
                Margin = new Padding(0)
            };
            pnlStatus.Controls.Add(lblStatus);

            // Cột 3: Tổng tiền đơn hàng
            var lblTotal = new Label
            {
                Text = $"{order.TotalAmount:N0} đ",
                AutoSize = true,
                MinimumSize = new Size(ScalePx(88), ScalePx(32)),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(111, 68, 43),
                BackColor = normalBg,
                Margin = new Padding(0, ScalePx(7), ScalePx(10), 0)
            };

            // Cột 4: Nút xem chi tiết
            var btnDetail = new RoundedButton
            {
                Text = "Chi tiết",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(ScalePx(10), ScalePx(4), ScalePx(10), ScalePx(4)),
                MinimumSize = new Size(ScalePx(66), ScalePx(28)),
                CornerRadius = ScalePx(8),
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 24, 16),
                NormalBackColor = Color.FromArgb(239, 234, 226),
                HoverBackColor = Color.FromArgb(226, 217, 204),
                PressedBackColor = Color.FromArgb(212, 200, 184),
                BorderThickness = 0F,
                Margin = new Padding(0, ScalePx(9), 0, 0)
            };
            btnDetail.Click += (_, _) => OpenOrderDetail(order);

            rowTable.Controls.Add(picOrder, 0, 0);
            rowTable.Controls.Add(infoStack, 1, 0);
            rowTable.Controls.Add(pnlStatus, 2, 0);
            rowTable.Controls.Add(lblTotal, 3, 0);
            rowTable.Controls.Add(btnDetail, 4, 0);

            rowCard.Controls.Add(rowTable);

            void ApplyHover(bool hovered)
            {
                var bg = hovered ? hoverBg : normalBg;
                rowCard.CardBackColor = bg;
                rowCard.BorderColor = hovered ? hoverBorder : normalBorder;
                rowTable.BackColor = bg;
                infoStack.BackColor = bg;
                lblTotal.BackColor = bg;
                picOrder.Invalidate();
                pnlStatus.Invalidate();
                btnDetail.Invalidate();
            }

            void AttachRowEvents(Control ctrl, bool attachClick)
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
                if (attachClick && ctrl != btnDetail)
                {
                    ctrl.Click += (_, _) => OpenOrderDetail(order);
                }
                foreach (Control child in ctrl.Controls)
                {
                    AttachRowEvents(child, attachClick && child != btnDetail);
                }
            }
            AttachRowEvents(rowCard, true);

            return rowCard;
        }

        private void OpenOrderDetail(OrderSummaryDto order)
        {
            if (_clientSocket != null)
            {
                using var detailForm = new OrderDetailForm(_clientSocket, order.Id);
                detailForm.ShowDialog(this);
                return;
            }

            MessageBox.Show(
                $"Mã đơn: {order.Id}\nNgày đặt: {order.CreatedAt:dd/MM/yyyy HH:mm}\nTrạng thái: {GetStatusText(order.Status)}\nTổng tiền: {order.TotalAmount:N0} đ",
                "Chi tiết đơn hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void UpdateSummary(IReadOnlyCollection<OrderSummaryDto> orders)
        {
            int totalCount = orders.Count;
            int completedCount = orders.Count(o => o.Status == OrderStatus.Completed);
            int processingCount = orders.Count(o =>
                o.Status == OrderStatus.Pending ||
                o.Status == OrderStatus.Confirmed ||
                o.Status == OrderStatus.Delivering);
            decimal totalSpent = orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .Sum(o => o.TotalAmount);

            lblOrderListTitle.Text = $"LỊCH SỬ ĐẶT HÀNG ({totalCount})";
            lblHeaderCountBadge.Text = $"{totalCount} đơn";

            lblTotalOrdersValue.Text = $"{totalCount} đơn";
            lblCompletedOrdersValue.Text = $"{completedCount} đơn";
            lblProcessingOrdersValue.Text = $"{processingCount} đơn";
            lblTotalSpentValue.Text = $"{totalSpent:N0} đ";
        }

        private static string GetUserMonogram(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "KH";

            var words = name
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 1)
                return char.ToUpperInvariant(words[0][0]).ToString();

            return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[^1][0])}";
        }

        private static (Color Back, Color Fore) GetStatusStyle(OrderStatus status) => status switch
        {
            OrderStatus.Pending => (Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14)),
            OrderStatus.Confirmed => (Color.FromArgb(224, 242, 254), Color.FromArgb(7, 89, 133)),
            OrderStatus.Delivering => (Color.FromArgb(245, 230, 211), Color.FromArgb(124, 71, 34)),
            OrderStatus.Completed => (Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52)),
            OrderStatus.Cancelled => (Color.FromArgb(253, 242, 240), Color.FromArgb(180, 60, 46)),
            _ => (Color.FromArgb(239, 234, 226), Color.FromArgb(44, 24, 16))
        };

        private static string GetStatusText(OrderStatus status) => status switch
        {
            OrderStatus.Pending => "Chờ xác nhận",
            OrderStatus.Confirmed => "Đã xác nhận",
            OrderStatus.Delivering => "Đang giao hàng",
            OrderStatus.Completed => "Hoàn thành",
            OrderStatus.Cancelled => "Đã hủy",
            _ => status.ToString()
        };

        private void OnServerOrderUpdated()
        {
            if (IsDisposed || Disposing || !IsHandleCreated) return;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed && !Disposing)
                    {
                        _ = LoadOrderHistoryAsync();
                    }
                }));
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private async void btnRefreshOrders_Click(object? sender, EventArgs e)
        {
            await LoadOrderHistoryAsync();
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_clientSocket != null)
            {
                _clientSocket.OrderUpdated -= OnServerOrderUpdated;
            }
            _loadCts.Cancel();
            _loadCts.Dispose();
            base.OnFormClosed(e);
        }
    }
}
