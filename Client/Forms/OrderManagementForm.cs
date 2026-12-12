using Client.Network;
using Shared.DTOs.Admin;
using Shared.Models;
using Shared.Protocol;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class OrderManagementForm : Form
    {
        private readonly ClientSocket _clientSocket;
        private bool _isLoggingOut = false;

        public OrderManagementForm() : this(null!)
        {
        }

        public OrderManagementForm(ClientSocket clientSocket)
        {
            InitializeComponent();
            _clientSocket = clientSocket;
        }

        private async void FormGiaoDienAdmin_Load(object sender, EventArgs e)
        {
            KhoiTaoCauTrucBang();
            await TaiDanhSachDonHangTuServerAsync();
            await TaiDanhSachMonAnTuServerAsync();
        }

        private void KhoiTaoCauTrucBang()
        {
            if (dgvDonHang.Columns.Count == 0)
            {
                dgvDonHang.Columns.Add("MaDon", "Mã đơn");
                dgvDonHang.Columns.Add("KhachHang", "Khách hàng");
                dgvDonHang.Columns.Add("DanhSachMon", "Danh sách món ăn");
                dgvDonHang.Columns.Add("TongTien", "Tổng tiền (VNĐ)");
                dgvDonHang.Columns.Add("TrangThai", "Trạng thái");
            }

            if (dgvDonDangXuLy.Columns.Count == 0)
            {
                dgvDonDangXuLy.Columns.Add("MaDon", "Mã đơn");
                dgvDonDangXuLy.Columns.Add("KhachHang", "Khách hàng");
                dgvDonDangXuLy.Columns.Add("DiaChi", "Địa chỉ giao");
                dgvDonDangXuLy.Columns.Add("DanhSachMon", "Danh sách món ăn");
                dgvDonDangXuLy.Columns.Add("TrangThai", "Trạng thái");
            }

            if (dgvMonAn.Columns.Count == 0)
            {
                dgvMonAn.Columns.Add("MaMon", "Mã món");
                dgvMonAn.Columns.Add("TenMon", "Tên món");
                dgvMonAn.Columns.Add("GiaTien", "Giá tiền (VNĐ)");
                dgvMonAn.Columns.Add("MoTa", "Mô tả");
            }

            DatLaiTrangThaiNutDonCho(false);
            DatLaiTrangThaiNutDonXuLy(OrderStatus.Pending, false);
        }

        private async Task<TResponse?> GuiVaNhanPacketAsync<TRequest, TResponse>(
            MessageType requestType,
            MessageType responseType,
            TRequest payload) where TResponse : class
        {
            if (_clientSocket == null)
            {
                MessageBox.Show("Chưa khởi tạo kết nối mạng tới Server.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            var stream = _clientSocket.GetStream();
            if (stream == null)
            {
                MessageBox.Show("Mất kết nối tới Server. Vui lòng khởi động lại ứng dụng.", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            var tcs = new TaskCompletionSource<Packet>(TaskCreationOptions.RunContinuationsAsynchronously);
            _clientSocket.Pending[responseType] = tcs;

            try
            {
                var bytes = Packet.Pack(requestType, payload);
                await PacketStream.WriteAsync(stream, bytes);

                var completedTask = await Task.WhenAny(tcs.Task, Task.Delay(5000));
                if (completedTask != tcs.Task)
                {
                    _clientSocket.Pending.TryRemove(responseType, out _);
                    MessageBox.Show("Server phản hồi quá chậm (Timeout).", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                var responsePacket = await tcs.Task;
                return Packet.Unpack<TResponse>(responsePacket.BodyBytes!);
            }
            catch (Exception ex)
            {
                _clientSocket.Pending.TryRemove(responseType, out _);
                MessageBox.Show($"Lỗi truyền dữ liệu qua mạng: {ex.Message}", "Lỗi mạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // =========================================================
        // 1. TAB ĐƠN CHỜ XÁC NHẬN (PENDING)
        // =========================================================

        private async Task TaiDanhSachDonHangTuServerAsync()
        {
            var response = await GuiVaNhanPacketAsync<AdminActionResponsePayload, GetAdminOrdersResponsePayload>(
                MessageType.C2S_GetAdminOrdersRequest,
                MessageType.S2C_GetAdminOrdersResponse,
                new AdminActionResponsePayload());

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi tải đơn hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvDonHang.Rows.Clear();
            dgvDonDangXuLy.Rows.Clear();

            foreach (var order in response.Orders)
            {
                var status = (OrderStatus)order.Status;
                string tenTrangThai = ChuyenTrangThaiSangChu(status);

                if (status == OrderStatus.Pending)
                {
                    dgvDonHang.Rows.Add(
                        order.Id.ToString(),
                        order.CustomerInfo,
                        order.ItemsSummary,
                        order.TotalPrice.ToString("N0"),
                        tenTrangThai);
                }
                else if (status == OrderStatus.Confirmed || status == OrderStatus.Delivering)
                {
                    dgvDonDangXuLy.Rows.Add(
                        order.Id.ToString(),
                        order.CustomerInfo,
                        order.ShippingAddress,
                        order.ItemsSummary,
                        tenTrangThai);
                }
            }

            XoaThongTinChiTietDonCho();
            XoaThongTinChiTietDonXuLy();
        }

        private void dgvDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDonHang.Rows[e.RowIndex];
            txtMaDon.Text = row.Cells["MaDon"].Value?.ToString();
            txtKhachHang.Text = row.Cells["KhachHang"].Value?.ToString();
            txtDanhSachMon.Text = row.Cells["DanhSachMon"].Value?.ToString();
            string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
            txtTrangThaiDon.Text = trangThai;

            bool dangChoXuLy = (trangThai == ChuyenTrangThaiSangChu(OrderStatus.Pending));
            DatLaiTrangThaiNutDonCho(dangChoXuLy);
        }

        private async void btnXacNhan_Click(object sender, EventArgs e)
        {
            await CapNhatTrangThaiDonAsync(txtMaDon.Text, txtTrangThaiDon.Text, OrderStatus.Confirmed);
        }

        private async void btnTuChoi_Click(object sender, EventArgs e)
        {
            await CapNhatTrangThaiDonAsync(txtMaDon.Text, txtTrangThaiDon.Text, OrderStatus.Cancelled);
        }

        // =========================================================
        // 2. TAB ĐƠN HÀNG ĐANG XỬ LÝ (CONFIRMED / DELIVERING)
        // =========================================================

        private void dgvDonDangXuLy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDonDangXuLy.Rows[e.RowIndex];
            txtMaDonXuLy.Text = row.Cells["MaDon"].Value?.ToString();
            txtKhachHangXuLy.Text = row.Cells["KhachHang"].Value?.ToString();
            txtDiaChiXuLy.Text = row.Cells["DiaChi"].Value?.ToString();
            txtDanhSachMonXuLy.Text = row.Cells["DanhSachMon"].Value?.ToString();
            string trangThai = row.Cells["TrangThai"].Value?.ToString() ?? "";
            txtTrangThaiXuLy.Text = trangThai;

            OrderStatus status = ChuyenChuSangTrangThai(trangThai);
            DatLaiTrangThaiNutDonXuLy(status, true);
        }

        private async void btnGiaoHang_Click(object sender, EventArgs e)
        {
            await CapNhatTrangThaiDonAsync(txtMaDonXuLy.Text, txtTrangThaiXuLy.Text, OrderStatus.Delivering);
        }

        private async void btnHoanThanh_Click(object sender, EventArgs e)
        {
            await CapNhatTrangThaiDonAsync(txtMaDonXuLy.Text, txtTrangThaiXuLy.Text, OrderStatus.Completed);
        }

        private async Task CapNhatTrangThaiDonAsync(string maDonText, string trangThaiHienTaiText, OrderStatus trangThaiMoi)
        {
            if (!Guid.TryParse(maDonText?.Trim(), out Guid orderId))
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng hợp lệ trong danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OrderStatus trangThaiHienTai = ChuyenChuSangTrangThai(trangThaiHienTaiText);

            var payload = new UpdateOrderStatusRequestPayload
            {
                OrderId = orderId,
                CurrentStatus = (int)trangThaiHienTai,
                NewStatus = (int)trangThaiMoi
            };

            var response = await GuiVaNhanPacketAsync<UpdateOrderStatusRequestPayload, AdminActionResponsePayload>(
                MessageType.C2S_UpdateOrderStatusRequest,
                MessageType.S2C_UpdateOrderStatusResponse,
                payload);

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi cập nhật đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Đơn hàng đã chuyển sang trạng thái: {ChuyenTrangThaiSangChu(trangThaiMoi)}",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            await TaiDanhSachDonHangTuServerAsync();
        }

        // =========================================================
        // 3. TAB CHỈNH SỬA THỰC ĐƠN (CRUD BẢNG PRODUCTS QUA MẠNG)
        // =========================================================

        private async Task TaiDanhSachMonAnTuServerAsync()
        {
            var response = await GuiVaNhanPacketAsync<AdminActionResponsePayload, GetAdminProductsResponsePayload>(
                MessageType.C2S_GetAdminProductsRequest,
                MessageType.S2C_GetAdminProductsResponse,
                new AdminActionResponsePayload());

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi tải thực đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvMonAn.Rows.Clear();
            foreach (var product in response.Products)
            {
                dgvMonAn.Rows.Add(
                    product.Id.ToString(),
                    product.Name,
                    product.Price.ToString("0.##"),
                    product.Description);
            }
        }

        private void dgvMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMonAn.Rows[e.RowIndex];
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
            txtGiaTien.Text = row.Cells["GiaTien"].Value?.ToString();
            txtMoTaMon.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private async void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuMon(out string tenMon, out decimal giaTien, out string moTa)) return;

            var payload = new SaveProductRequestPayload
            {
                Name = tenMon,
                Price = giaTien,
                Description = moTa
            };

            var response = await GuiVaNhanPacketAsync<SaveProductRequestPayload, AdminActionResponsePayload>(
                MessageType.C2S_AddProductRequest,
                MessageType.S2C_AddProductResponse,
                payload);

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi thêm món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XoaFormNhapMon();
            MessageBox.Show(response.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await TaiDanhSachMonAnTuServerAsync();
        }

        private async void btnLuuMon_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong bảng trước khi lưu sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMonStr = dgvMonAn.CurrentRow.Cells["MaMon"].Value?.ToString() ?? "";
            if (!Guid.TryParse(maMonStr, out Guid productId))
            {
                MessageBox.Show("Mã món được chọn không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!KiemTraDuLieuMon(out string tenMon, out decimal giaTien, out string moTa)) return;

            var payload = new SaveProductRequestPayload
            {
                Id = productId,
                Name = tenMon,
                Price = giaTien,
                Description = moTa
            };

            var response = await GuiVaNhanPacketAsync<SaveProductRequestPayload, AdminActionResponsePayload>(
                MessageType.C2S_UpdateProductRequest,
                MessageType.S2C_UpdateProductResponse,
                payload);

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi cập nhật món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(response.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await TaiDanhSachMonAnTuServerAsync();
        }

        private async void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một món trong bảng để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maMonStr = dgvMonAn.CurrentRow.Cells["MaMon"].Value?.ToString() ?? "";
            string tenMon = dgvMonAn.CurrentRow.Cells["TenMon"].Value?.ToString() ?? "";

            if (!Guid.TryParse(maMonStr, out Guid productId))
            {
                MessageBox.Show("Mã món được chọn không hợp lệ.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa món \"{tenMon}\" khỏi thực đơn?",
                "Xác nhận xóa món",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            var response = await GuiVaNhanPacketAsync<DeleteProductRequestPayload, AdminActionResponsePayload>(
                MessageType.C2S_DeleteProductRequest,
                MessageType.S2C_DeleteProductResponse,
                new DeleteProductRequestPayload { Id = productId });

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Không thể xóa món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XoaFormNhapMon();
            MessageBox.Show(response.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await TaiDanhSachMonAnTuServerAsync();
        }

        // =========================================================
        // HÀM HỖ TRỢ & ĐĂNG XUẤT
        // =========================================================

        private bool KiemTraDuLieuMon(out string tenMon, out decimal giaTien, out string moTa)
        {
            tenMon = txtTenMon.Text.Trim();
            moTa = txtMoTaMon.Text.Trim();
            giaTien = 0;

            if (string.IsNullOrEmpty(tenMon))
            {
                MessageBox.Show("Tên món không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenMon.Focus();
                return false;
            }

            if (!decimal.TryParse(txtGiaTien.Text.Trim(), out giaTien) || giaTien < 0)
            {
                MessageBox.Show("Giá tiền phải là số hợp lệ và không được âm!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtGiaTien.Focus();
                return false;
            }

            return true;
        }

        private void XoaFormNhapMon()
        {
            txtTenMon.Clear();
            txtGiaTien.Clear();
            txtMoTaMon.Clear();
            txtTenMon.Focus();
        }

        private void XoaThongTinChiTietDonCho()
        {
            txtMaDon.Clear();
            txtKhachHang.Clear();
            txtDanhSachMon.Clear();
            txtTrangThaiDon.Clear();
            DatLaiTrangThaiNutDonCho(false);
        }

        private void XoaThongTinChiTietDonXuLy()
        {
            txtMaDonXuLy.Clear();
            txtKhachHangXuLy.Clear();
            txtDiaChiXuLy.Clear();
            txtDanhSachMonXuLy.Clear();
            txtTrangThaiXuLy.Clear();
            DatLaiTrangThaiNutDonXuLy(OrderStatus.Pending, false);
        }

        private void DatLaiTrangThaiNutDonCho(bool enabled)
        {
            btnXacNhan.Enabled = enabled;
            btnTuChoi.Enabled = enabled;
        }

        private void DatLaiTrangThaiNutDonXuLy(OrderStatus status, bool hasSelection)
        {
            btnGiaoHang.Enabled = hasSelection && status == OrderStatus.Confirmed;
            btnHoanThanh.Enabled = hasSelection && (status == OrderStatus.Confirmed || status == OrderStatus.Delivering);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi phiên làm việc Admin?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan == DialogResult.Yes)
            {
                _isLoggingOut = true;
                this.Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            if (_isLoggingOut)
            {
                var loginForm = Application.OpenForms.OfType<LogInForm>().FirstOrDefault();
                if (loginForm != null)
                {
                    loginForm.Show();
                    return;
                }
            }
            Application.Exit();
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