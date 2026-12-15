using Client.Network;
using Shared.DTOs.Admin;
using Shared.Models;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client.Forms
{
    public partial class OrderManagementForm : Form
    {
        private readonly ClientSocket _clientSocket;
        private bool _isLoggingOut = false;
        private readonly List<KhachHangHienThi> _danhSachKhachHangGoc = new();

        private sealed class KhachHangHienThi
        {
            public string Id { get; set; } = "";
            public string Ten { get; set; } = "";
            public string SoDienThoai { get; set; } = "";
            public string Email { get; set; } = "";
        }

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
            await TaiDanhSachKhachHangTuServerAsync();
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
                dgvMonAn.Columns.Add("DuongDanAnh", "Đường dẫn ảnh");
            }

            if (dgvKhachHang.Columns.Count == 0)
            {
                dgvKhachHang.Columns.Add("Id", "Mã KH");
                dgvKhachHang.Columns["Id"]!.Visible = false;
                dgvKhachHang.Columns.Add("Ten", "Tên khách hàng");
                dgvKhachHang.Columns.Add("SoDienThoai", "Số điện thoại");
                dgvKhachHang.Columns.Add("Email", "Email");
            }

            DatLaiTrangThaiNutDonCho(false);
            DatLaiTrangThaiNutDonXuLy(OrderStatus.Pending, false);
            LocDanhSachKhachHang();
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

        private async void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (!Guid.TryParse(txtMaDonXuLy.Text.Trim(), out _))
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng hợp lệ trong danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? lyDoHuy = MoHopThoaiChonLyDoHuy();
            if (string.IsNullOrWhiteSpace(lyDoHuy)) return;

            await CapNhatTrangThaiDonAsync(txtMaDonXuLy.Text, txtTrangThaiXuLy.Text, OrderStatus.Cancelled, lyDoHuy);
        }

        private string? MoHopThoaiChonLyDoHuy()
        {
            using var dialog = new Form
            {
                Text = "Chọn lý do hủy đơn",
                Size = new Size(440, 290),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblChon = new Label
            {
                Text = "Lý do hủy đơn:",
                Location = new Point(18, 18),
                AutoSize = true
            };

            var cboLyDo = new ComboBox
            {
                Location = new Point(18, 44),
                Width = 386,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboLyDo.Items.AddRange(new object[]
            {
                "Hết món / thiếu nguyên liệu",
                "Khách hàng yêu cầu hủy đơn",
                "Không liên hệ được với khách hàng",
                "Địa chỉ giao hàng ngoài phạm vi hỗ trợ",
                "Khác"
            });
            cboLyDo.SelectedIndex = 0;

            var lblKhac = new Label
            {
                Text = "Lý do cụ thể :",
                Location = new Point(18, 82),
                AutoSize = true
            };

            var txtLyDoKhac = new TextBox
            {
                Location = new Point(18, 108),
                Size = new Size(386, 76),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                MaxLength = 100,
                Enabled = false
            };

            cboLyDo.SelectedIndexChanged += (_, _) =>
            {
                bool chonKhac = cboLyDo.SelectedItem?.ToString() == "Khác";
                txtLyDoKhac.Enabled = chonKhac;
                if (chonKhac)
                {
                    txtLyDoKhac.Focus();
                }
                else
                {
                    txtLyDoKhac.Clear();
                }
            };

            var btnDongY = new Button
            {
                Text = "Đồng ý",
                Location = new Point(214, 200),
                Size = new Size(90, 34)
            };

            var btnDong = new Button
            {
                Text = "Đóng",
                Location = new Point(314, 200),
                Size = new Size(90, 34),
                DialogResult = DialogResult.Cancel
            };

            string? ketQua = null;
            btnDongY.Click += (_, _) =>
            {
                string luaChon = cboLyDo.SelectedItem?.ToString() ?? "";
                if (luaChon == "Khác")
                {
                    string cuThe = txtLyDoKhac.Text.Trim();
                    if (string.IsNullOrEmpty(cuThe))
                    {
                        MessageBox.Show("Vui lòng nhập lý do hủy cụ thể!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtLyDoKhac.Focus();
                        return;
                    }
                    ketQua = cuThe;
                }
                else
                {
                    ketQua = luaChon;
                }

                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            };

            dialog.Controls.AddRange(new Control[]
            {
                lblChon,
                cboLyDo,
                lblKhac,
                txtLyDoKhac,
                btnDongY,
                btnDong
            });
            dialog.AcceptButton = btnDongY;
            dialog.CancelButton = btnDong;

            return dialog.ShowDialog(this) == DialogResult.OK ? ketQua : null;
        }

        private async Task CapNhatTrangThaiDonAsync(
            string maDonText,
            string trangThaiHienTaiText,
            OrderStatus trangThaiMoi,
            string? adminNote = null)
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
                NewStatus = (int)trangThaiMoi,
                AdminNote = adminNote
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

            string thongBao = string.IsNullOrWhiteSpace(adminNote)
                ? $"Đơn hàng đã chuyển sang trạng thái: {ChuyenTrangThaiSangChu(trangThaiMoi)}"
                : $"Đơn hàng đã chuyển sang trạng thái: {ChuyenTrangThaiSangChu(trangThaiMoi)}\nLý do (Admin Note): {adminNote}";

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
                    product.Description,
                    product.ImagePath);
            }
        }

        private void dgvMonAn_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMonAn.Rows[e.RowIndex];
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
            txtGiaTien.Text = row.Cells["GiaTien"].Value?.ToString();
            txtMoTaMon.Text = row.Cells["MoTa"].Value?.ToString();
            txtDuongDanAnh.Text = row.Cells["DuongDanAnh"].Value?.ToString();
        }

        private async void btnThemMon_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuMon(out string tenMon, out decimal giaTien, out string moTa)) return;

            var payload = new SaveProductRequestPayload
            {
                Name = tenMon,
                Price = giaTien,
                Description = moTa,
                ImagePath = txtDuongDanAnh.Text.Trim()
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
                Description = moTa,
                ImagePath = txtDuongDanAnh.Text.Trim()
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
        // 4. TAB QUẢN LÝ KHÁCH HÀNG
        // =========================================================

        private async Task TaiDanhSachKhachHangTuServerAsync()
        {
            var response = await GuiVaNhanPacketAsync<AdminActionResponsePayload, GetAdminCustomersResponsePayload>(
                MessageType.C2S_GetAdminCustomersRequest,
                MessageType.S2C_GetAdminCustomersResponse,
                new AdminActionResponsePayload());

            if (response == null) return;

            if (!response.Success)
            {
                MessageBox.Show(response.Message, "Lỗi tải khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _danhSachKhachHangGoc.Clear();
            foreach (var customer in response.Customers)
            {
                _danhSachKhachHangGoc.Add(new KhachHangHienThi
                {
                    Id = customer.Id.ToString(),
                    Ten = customer.FullName,
                    SoDienThoai = customer.PhoneNumber,
                    Email = customer.Email
                });
            }

            LocDanhSachKhachHang();
        }

        private void txtTimKhachHang_TextChanged(object sender, EventArgs e)
        {
            LocDanhSachKhachHang();
        }

        private void LocDanhSachKhachHang()
        {
            string tuKhoa = txtTimKhachHang.Text.Trim();
            var ketQua = string.IsNullOrEmpty(tuKhoa)
                ? _danhSachKhachHangGoc
                : _danhSachKhachHangGoc.Where(kh =>
                    kh.Ten.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                    kh.SoDienThoai.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvKhachHang.Rows.Clear();
            foreach (var kh in ketQua)
            {
                dgvKhachHang.Rows.Add(kh.Id, kh.Ten, kh.SoDienThoai, kh.Email);
            }

            txtTenKhachHang.Clear();
            txtSdtKhachHang.Clear();
            txtEmailKhachHang.Clear();
            btnXemChiTietKhachHang.Enabled = false;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
            txtTenKhachHang.Text = row.Cells["Ten"].Value?.ToString();
            txtSdtKhachHang.Text = row.Cells["SoDienThoai"].Value?.ToString();
            txtEmailKhachHang.Text = row.Cells["Email"].Value?.ToString();
            btnXemChiTietKhachHang.Enabled = true;
        }

        private void btnXemChiTietKhachHang_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null) return;

            string maKh = dgvKhachHang.CurrentRow.Cells["Id"].Value?.ToString() ?? "";
            string tenKh = dgvKhachHang.CurrentRow.Cells["Ten"].Value?.ToString() ?? "";

            // TODO: Mở form chi tiết khách hàng của Duy Minh và truyền maKh vào đây
            MessageBox.Show($"Đã chọn khách hàng: {tenKh} (ID: {maKh})", "Chi tiết khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtDuongDanAnh.Clear();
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
            btnHuyDon.Enabled = hasSelection && (status == OrderStatus.Confirmed || status == OrderStatus.Delivering);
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
            OrderStatus.Cancelled => "Bị hủy",
            _ => "Không xác định"
        };

        private OrderStatus ChuyenChuSangTrangThai(string text) => text switch
        {
            "Đang chờ" => OrderStatus.Pending,
            "Đã xác nhận" => OrderStatus.Confirmed,
            "Đang giao" => OrderStatus.Delivering,
            "Hoàn thành" => OrderStatus.Completed,
            "Bị hủy" or "Từ chối" => OrderStatus.Cancelled,
            _ => OrderStatus.Pending
        };

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Chọn hình ảnh món ăn",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp|Tất cả tệp (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                txtDuongDanAnh.Text = openFileDialog.FileName;
            }
        }
    }
}