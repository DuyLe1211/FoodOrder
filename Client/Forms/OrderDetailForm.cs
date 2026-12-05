using Client.Controls;
using Client.Network;
using Client.Services;
using Shared.DTOs.Orders;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class OrderDetailForm : Form
    {
        private readonly OrderService? _orderService;
        private readonly Guid _orderId;

        private static readonly (Color Start, Color End, Color Text)[] MonogramPalettes =
        {
            (Color.FromArgb(239, 230, 218), Color.FromArgb(226, 211, 192), Color.FromArgb(74, 44, 29)),
            (Color.FromArgb(232, 221, 208), Color.FromArgb(216, 197, 176), Color.FromArgb(62, 36, 23)),
            (Color.FromArgb(242, 229, 215), Color.FromArgb(229, 206, 182), Color.FromArgb(107, 63, 36)),
            (Color.FromArgb(234, 228, 220), Color.FromArgb(218, 208, 195), Color.FromArgb(44, 24, 16))
        };

        public OrderDetailForm()
        {
            InitializeComponent();
            _orderId = Guid.NewGuid();
        }

        public OrderDetailForm(ClientSocket clientSocket, Guid orderId)
        {
            InitializeComponent();
            _orderService = new OrderService(clientSocket);
            _orderId = orderId;
        }

        private int ScalePx(int px) => (int)Math.Round(px * Math.Max(1f, DeviceDpi / 96f));

        private async void OrderDetailForm_Load(object? sender, EventArgs e)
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

            if (_orderService == null)
                return;

            var response = await _orderService.GetOrderDetailAsync(_orderId);
            if (response == null || !response.Success || response.OrderDetail == null)
            {
                MessageBox.Show(response?.Message ?? "Không tải được thông tin chi tiết đơn hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            BindOrderData(response.OrderDetail);
        }

        private void OrderDetailForm_Resize(object? sender, EventArgs e)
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

        private void BindOrderData(OrderDetailDto detail)
        {
            lblOrderMeta.Text = $"Mã đơn: {detail.OrderId}  •  Ngày đặt: {detail.CreatedAt:dd/MM/yyyy HH:mm}";

            var (badgeBg, badgeFg) = GetStatusStyle(detail.Status);
            pnlStatusBadge.CardBackColor = badgeBg;
            lblStatus.BackColor = badgeBg;
            lblStatus.ForeColor = badgeFg;
            lblStatus.Text = GetStatusText(detail.Status);

            lblCustomerName.Text = string.IsNullOrWhiteSpace(detail.CustomerName) ? "—" : detail.CustomerName;
            lblPhone.Text = string.IsNullOrWhiteSpace(detail.PhoneNumber) ? "—" : detail.PhoneNumber;
            lblAddress.Text = string.IsNullOrWhiteSpace(detail.DeliveryAddress) ? "—" : detail.DeliveryAddress;
            lblNote.Text = string.IsNullOrWhiteSpace(detail.Note) ? "Không có" : detail.Note;

            int totalQty = detail.Items.Sum(x => x.Quantity);
            lblItemsTitle.Text = $"DANH SÁCH MÓN ĐÃ ĐẶT ({totalQty})";

            RenderOrderItems(detail.Items);

            decimal subTotal = detail.Items.Sum(x => x.UnitPrice * x.Quantity);
            decimal grandTotal = detail.TotalAmount > 0 ? detail.TotalAmount : (subTotal + detail.ShippingFee);

            lblSubTotalTitle.Text = $"Tạm tính ({totalQty} món)";
            lblSubTotal.Text = $"{subTotal:N0} đ";
            lblShippingFee.Text = $"{detail.ShippingFee:N0} đ";
            lblTotalAmount.Text = $"{grandTotal:N0} đ";
        }

        private void RenderOrderItems(List<OrderItemDto> items)
        {
            tblOrderItems.SuspendLayout();
            tblOrderItems.Controls.Clear();
            tblOrderItems.RowStyles.Clear();

            if (items.Count == 0)
            {
                tblOrderItems.RowCount = 1;
                tblOrderItems.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                var lblEmpty = new Label
                {
                    Text = "Không có món ăn nào trong đơn hàng này.",
                    Font = new Font("Segoe UI", 9.2F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(122, 107, 98),
                    BackColor = Color.White,
                    Dock = DockStyle.Fill,
                    Height = ScalePx(54),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                tblOrderItems.Controls.Add(lblEmpty, 0, 0);
            }
            else
            {
                tblOrderItems.RowCount = items.Count;
                for (int i = 0; i < items.Count; i++)
                {
                    tblOrderItems.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    tblOrderItems.Controls.Add(CreateOrderItemRow(items[i], i), 0, i);
                }
            }

            tblOrderItems.ResumeLayout(true);
        }

        private RoundedPanel CreateOrderItemRow(OrderItemDto item, int index)
        {
            var rowBg = Color.FromArgb(250, 248, 245);
            var rowBorder = Color.FromArgb(230, 223, 213);

            var rowCard = new RoundedPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Fill,
                CornerRadius = ScalePx(12),
                CardBackColor = rowBg,
                BorderColor = rowBorder,
                BorderThickness = 1F,
                Margin = new Padding(0, 0, 0, ScalePx(9)),
                Padding = new Padding(ScalePx(12), ScalePx(10), ScalePx(14), ScalePx(11))
            };

            var rowTable = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = rowBg,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            rowTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var palette = MonogramPalettes[index % MonogramPalettes.Length];
            var picItem = new RoundedPictureBox
            {
                Size = new Size(ScalePx(46), ScalePx(46)),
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

            var infoStack = new BufferedTableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = rowBg,
                Margin = new Padding(0, ScalePx(3), ScalePx(10), 0),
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

            var qtyBadge = new RoundedPanel
            {
                Anchor = AnchorStyles.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                CornerRadius = ScalePx(8),
                CardBackColor = Color.FromArgb(239, 234, 226),
                BorderThickness = 0F,
                Padding = new Padding(ScalePx(10), ScalePx(4), ScalePx(10), ScalePx(4)),
                Margin = new Padding(ScalePx(4), ScalePx(9), ScalePx(12), 0)
            };

            var lblQty = new Label
            {
                Text = $"x{item.Quantity}",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 24, 16),
                BackColor = Color.FromArgb(239, 234, 226),
                Margin = new Padding(0)
            };
            qtyBadge.Controls.Add(lblQty);

            var lblSubTotal = new Label
            {
                Text = $"{(item.UnitPrice * item.Quantity):N0} đ",
                AutoSize = true,
                MinimumSize = new Size(ScalePx(88), ScalePx(32)),
                TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Right,
                Font = new Font("Segoe UI", 9.8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(111, 68, 43),
                BackColor = rowBg,
                Margin = new Padding(0, ScalePx(7), 0, 0)
            };

            rowTable.Controls.Add(picItem, 0, 0);
            rowTable.Controls.Add(infoStack, 1, 0);
            rowTable.Controls.Add(qtyBadge, 2, 0);
            rowTable.Controls.Add(lblSubTotal, 3, 0);

            rowCard.Controls.Add(rowTable);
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

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
