using System;
using System.Drawing;
using System.Windows.Forms;
using Shared.DTOs.Orders;
using Shared.Models;

namespace Client.Controls
{
    public partial class OrderRowControl : UserControl
    {
        private readonly OrderSummaryDto _order;
        public event Action<OrderSummaryDto>? OrderClicked;

        public OrderRowControl(OrderSummaryDto order)
        {
            InitializeComponent();
            _order = order;

            lblOrderId.Text = $"Mã đơn: {order.Id}";
            SetStatusDisplay(order.Status);

            Click += Row_Click;
            lblOrderId.Click += Row_Click;
            lblStatus.Click += Row_Click;
        }

        private void SetStatusDisplay(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Pending:
                    lblStatus.Text = "Trạng thái: Đang chờ xác nhận";
                    lblStatus.ForeColor = Color.Red;
                    break;
                case OrderStatus.Confirmed:
                    lblStatus.Text = "Trạng thái: Đã xác nhận";
                    lblStatus.ForeColor = Color.DarkOrange;
                    break;
                case OrderStatus.Delivering:
                    lblStatus.Text = "Trạng thái: Đang giao";
                    lblStatus.ForeColor = Color.Green;
                    break;
                case OrderStatus.Completed:
                    lblStatus.Text = "Trạng thái: Hoàn thành";
                    lblStatus.ForeColor = Color.DarkGreen;
                    break;
                case OrderStatus.Cancelled:
                    lblStatus.Text = "Trạng thái: Đã hủy";
                    lblStatus.ForeColor = Color.Gray;
                    break;
            }
        }

        private void Row_Click(object? sender, EventArgs e)
        {
            OrderClicked?.Invoke(_order);
        }
    }
}