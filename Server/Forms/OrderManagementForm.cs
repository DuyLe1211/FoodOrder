using Server.Services;
using Shared.Models;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server.Forms
{
    public partial class OrderManagementForm : Form
    {
        private readonly OrderService _orderService;

        public OrderManagementForm()
        {
            InitializeComponent();
            _orderService = new OrderService();
        }

        private async void FormGiaoDienAdmin_Load(object sender, EventArgs e)
        {
            KhoiTaoCauTrucBang();
            await TaiDanhSachDonHangTuDBAsync();
            TaiDanhSachMonAnTuDB();
        }

        private void KhoiTaoCauTrucBang()
        {
            if (dgvDonHang.Columns.Count == 0)
            {
                dgvDonHang.Columns.Add("MaDon", "Mã đơn");
                dgvDonHang.Columns.Add("KhachHang", "Tên / ID khách hàng");
                dgvDonHang.Columns.Add("DanhSachMon", "Danh sách món ăn");
                dgvDonHang.Columns.Add("TrangThai", "Trạng thái");
            }

            if (dgvMonAn.Columns.Count == 0)
            {
                dgvMonAn.Columns.Add("MaMon", "Mã món");
                dgvMonAn.Columns.Add("TenMon", "Tên món");
                dgvMonAn.Columns.Add("GiaTien", "Giá tiền (VNĐ)");
                dgvMonAn.Columns.Add("TrangThai", "Trạng thái");
            }

            btnXacNhan.Enabled = false;
            btnTuChoi.Enabled = false;
        }

        // Hàm để luồng mạng (Server/Network) gọi khi có đơn mới từ Client gửi lên
        public void NhanDonHangMoiRealTime(string maDon, string khachHang, string dsMon, OrderStatus status = OrderStatus.Pending)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => NhanDonHangMoiRealTime(maDon, khachHang, dsMon, status)));
                return;
            }

            dgvDonHang.Rows.Insert(0, maDon, khachHang, dsMon, ChuyenTrangThaiSangChu(status));
        }

        private void dgvDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDonHang.Rows[e.RowIndex];
            txtMaDon.Text = row.Cells["MaDon"].Value?.ToString();
            txtKhachHang.Text = row.Cells["KhachHang"].Value?.ToString();
            txtDanhSachMon.Text = row.Cells["DanhSachMon"].Value?.ToString();
            string trangThai = row.Cells["TrangThai"].Value?.ToString();
            txtTrangThaiDon.Text = trangThai;

            bool dangChoXuLy = (trangThai == ChuyenTrangThaiSangChu(OrderStatus.Pending));
            btnXacNhan.Enabled = dangChoXuLy;
            btnTuChoi.Enabled = dangChoXuLy;
        }

        private async void btnXacNhan_Click(object sender, EventArgs e)
        {
            await XuLyTrangThaiDonAsync(OrderStatus.Confirmed);
        }

        private async void btnTuChoi_Click(object sender, EventArgs e)
        {
            await XuLyTrangThaiDonAsync(OrderStatus.Cancelled);
        }

        private async Task XuLyTrangThaiDonAsync(OrderStatus trangThaiMoi)
        {
            if (string.IsNullOrEmpty(txtMaDon.Text)) return;

            string maDonText = txtMaDon.Text.Trim();
            OrderStatus trangThaiHienTai = ChuyenChuSangTrangThai(txtTrangThaiDon.Text);

            // Nếu là mã Guid thật từ SQL Server thì gọi OrderService để cập nhật cột Status
            if (Guid.TryParse(maDonText, out Guid orderId))
            {
                var result = await _orderService.ChangeOrderStatusAsync(orderId, trangThaiHienTai, trangThaiMoi);
                if (!result.Success)
                {
                    MessageBox.Show(result.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string tenTrangThaiMoi = ChuyenTrangThaiSangChu(trangThaiMoi);
            txtTrangThaiDon.Text = tenTrangThaiMoi;

            if (dgvDonHang.CurrentRow != null)
            {
                dgvDonHang.CurrentRow.Cells["TrangThai"].Value = tenTrangThaiMoi;
            }

            btnXacNhan.Enabled = false;
            btnTuChoi.Enabled = false;

            MessageBox.Show($"Đơn hàng {maDonText} đã chuyển sang trạng thái: {tenTrangThaiMoi}",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // CHỈNH SỬA MÓN ĐỂ BÁN
        private void dgvMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMonAn.Rows[e.RowIndex];
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
            txtGiaTien.Text = row.Cells["GiaTien"].Value?.ToString();
            cboTrangThaiMon.SelectedItem = row.Cells["TrangThai"].Value?.ToString();
        }

        private void btnLuuMon_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong bảng trước khi lưu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenMon = txtTenMon.Text.Trim();
            if (string.IsNullOrEmpty(tenMon))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenMon.Focus();
                return;
            }

            if (!decimal.TryParse(txtGiaTien.Text.Trim(), out decimal giaTien) || giaTien < 0)
            {
                MessageBox.Show("Giá tiền phải là số hợp lệ và không được âm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGiaTien.Focus();
                return;
            }

            string trangThai = cboTrangThaiMon.SelectedItem?.ToString() ?? "Còn hàng";

            dgvMonAn.CurrentRow.Cells["TenMon"].Value = tenMon;
            dgvMonAn.CurrentRow.Cells["GiaTien"].Value = giaTien;
            dgvMonAn.CurrentRow.Cells["TrangThai"].Value = trangThai;

            MessageBox.Show("Đã lưu thông tin món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            string tenMon = txtTenMon.Text.Trim();
            if (string.IsNullOrEmpty(tenMon))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenMon.Focus();
                return;
            }

            if (!decimal.TryParse(txtGiaTien.Text.Trim(), out decimal giaTien) || giaTien < 0)
            {
                MessageBox.Show("Giá tiền phải là số hợp lệ và không được âm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGiaTien.Focus();
                return;
            }

            string trangThai = cboTrangThaiMon.SelectedItem?.ToString() ?? "Còn hàng";
            string maMonMoi = "M" + (dgvMonAn.Rows.Count + 1).ToString("D2");

            dgvMonAn.Rows.Add(maMonMoi, tenMon, giaTien, trangThai);

            txtTenMon.Clear();
            txtGiaTien.Clear();
            cboTrangThaiMon.SelectedIndex = 0;
            txtTenMon.Focus();

            MessageBox.Show($"Đã thêm món \"{tenMon}\" thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ĐĂNG XUẤT
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi phiên làm việc Admin?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private async Task TaiDanhSachDonHangTuDBAsync()
        {
            DataTable dt = await _orderService.GetAllOrdersAsync();

            if (dt.Rows.Count > 0)
            {
                dgvDonHang.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string maDon = row["Id"].ToString();
                    string khachHang = dt.Columns.Contains("ReceiverName") ? row["ReceiverName"].ToString() : "Khách hàng";
                    string dsMon = dt.Columns.Contains("Note") ? row["Note"].ToString() : "";
                    int statusVal = dt.Columns.Contains("Status") ? Convert.ToInt32(row["Status"]) : 0;

                    dgvDonHang.Rows.Add(maDon, khachHang, dsMon, ChuyenTrangThaiSangChu((OrderStatus)statusVal));
                }
            }
            else
            {
                // Dữ liệu mẫu hiển thị tạm khi chưa có database trên máy
                dgvDonHang.Rows.Add("DH01", "Nguyễn Văn A (KH01)", "2x Cà phê sữa đá\r\n1x Bánh mì ốp la", ChuyenTrangThaiSangChu(OrderStatus.Pending));
                dgvDonHang.Rows.Add("DH02", "Trần Thị B (KH02)", "1x Trà đào cam sả", ChuyenTrangThaiSangChu(OrderStatus.Confirmed));
            }
        }

        private void TaiDanhSachMonAnTuDB()
        {
            dgvMonAn.Rows.Add("M01", "Cà phê sữa đá", 25000, "Còn hàng");
            dgvMonAn.Rows.Add("M02", "Bánh mì ốp la", 20000, "Còn hàng");
            dgvMonAn.Rows.Add("M03", "Trà đào cam sả", 35000, "Hết hàng");
        }

        private string ChuyenTrangThaiSangChu(OrderStatus status) => status switch
        {
            OrderStatus.Pending => "Đang chờ",
            OrderStatus.Confirmed => "Đã xác nhận",
            OrderStatus.Delivering => "Đang giao",
            OrderStatus.Completed => "Hoàn thành",
            OrderStatus.Cancelled => "Từ chối",
            _ => "Không xác định"
        };

        private OrderStatus ChuyenChuSangTrangThai(string text) => text switch
        {
            "Đang chờ" => OrderStatus.Pending,
            "Đã xác nhận" => OrderStatus.Confirmed,
            "Đang giao" => OrderStatus.Delivering,
            "Hoàn thành" => OrderStatus.Completed,
            "Từ chối" => OrderStatus.Cancelled,
            _ => OrderStatus.Pending
        };
    }
}