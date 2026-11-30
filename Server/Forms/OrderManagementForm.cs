using System;
using System.Threading;
using System.Windows.Forms;

namespace Server.Forms
{
    public partial class OrderManagementForm : Form
    {
        private volatile bool _isListening = true;
        private Thread _socketThread;

        public OrderManagementForm()
        {
            InitializeComponent();
        }

        private void FormGiaoDienAdmin_Load(object sender, EventArgs e)
        {
            KhoiTaoCauTrucBang();
            TaiDanhSachDonHangTuDB();
            TaiDanhSachMonAnTuDB();

            _socketThread = new Thread(LangNgheDonHangTuSocket);
            _socketThread.IsBackground = true;
            _socketThread.Start();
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

        // XÁC NHẬN ĐƠN HÀNG
        private void LangNgheDonHangTuSocket()
        {
            while (_isListening)
            {
                try
                {
                    Thread.Sleep(500);
                }
                catch
                {
                    if (!_isListening) break;
                }
            }
        }

        public void NhanDonHangMoiRealTime(string maDon, string khachHang, string dsMon, string trangThai)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => NhanDonHangMoiRealTime(maDon, khachHang, dsMon, trangThai)));
                return;
            }

            dgvDonHang.Rows.Insert(0, maDon, khachHang, dsMon, trangThai);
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

            bool dangChoXuLy = (trangThai == "Đang chờ");
            btnXacNhan.Enabled = dangChoXuLy;
            btnTuChoi.Enabled = dangChoXuLy;
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            XuLyTrangThaiDon("Đã xác nhận");
        }

        private void btnTuChoi_Click(object sender, EventArgs e)
        {
            XuLyTrangThaiDon("Từ chối");
        }

        private void XuLyTrangThaiDon(string trangThaiMoi)
        {
            if (string.IsNullOrEmpty(txtMaDon.Text)) return;

            string maDon = txtMaDon.Text;

            txtTrangThaiDon.Text = trangThaiMoi;
            if (dgvDonHang.CurrentRow != null)
            {
                dgvDonHang.CurrentRow.Cells["TrangThai"].Value = trangThaiMoi;
            }

            btnXacNhan.Enabled = false;
            btnTuChoi.Enabled = false;

            MessageBox.Show($"Đơn hàng {maDon} đã chuyển sang trạng thái: {trangThaiMoi}",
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
            string maMon = dgvMonAn.CurrentRow.Cells["MaMon"].Value?.ToString();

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
                _isListening = false;

                this.Close();
            }
        }

       







        private void TaiDanhSachDonHangTuDB()
        {
            dgvDonHang.Rows.Add("DH01", "Nguyễn Văn A (KH01)", "2x Cà phê sữa đá\r\n1x Bánh mì ốp la", "Đang chờ");
            dgvDonHang.Rows.Add("DH02", "Trần Thị B (KH02)", "1x Trà đào cam sả", "Đã xác nhận");
        }

        private void TaiDanhSachMonAnTuDB()
        {
            dgvMonAn.Rows.Add("M01", "Cà phê sữa đá", 25000, "Còn hàng");
            dgvMonAn.Rows.Add("M02", "Bánh mì ốp la", 20000, "Còn hàng");
            dgvMonAn.Rows.Add("M03", "Trà đào cam sả", 35000, "Hết hàng");
        }

        
    }
}