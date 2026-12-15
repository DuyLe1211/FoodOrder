namespace Client.Forms
{
    partial class OrderManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            btnDangXuat = new Button();
            lblTieuDe = new Label();
            tabAdmin = new TabControl();
            tpXacNhanDon = new TabPage();
            grpChiTietDonHang = new GroupBox();
            btnTuChoi = new Button();
            btnXacNhan = new Button();
            txtTrangThaiDon = new TextBox();
            txtDanhSachMon = new TextBox();
            txtKhachHang = new TextBox();
            txtMaDon = new TextBox();
            lblTrangThaiDon = new Label();
            lblDanhSachMon = new Label();
            lblKhachHang = new Label();
            lblMaDon = new Label();
            dgvDonHang = new DataGridView();
            tpDonDangXuLy = new TabPage();
            grpXuLyDon = new GroupBox();
            btnHuyDon = new Button();
            btnHoanThanh = new Button();
            btnGiaoHang = new Button();
            txtTrangThaiXuLy = new TextBox();
            txtDanhSachMonXuLy = new TextBox();
            txtDiaChiXuLy = new TextBox();
            txtKhachHangXuLy = new TextBox();
            txtMaDonXuLy = new TextBox();
            lblTrangThaiXuLy = new Label();
            lblDanhSachMonXuLy = new Label();
            lblDiaChiXuLy = new Label();
            lblKhachHangXuLy = new Label();
            lblMaDonXuLy = new Label();
            dgvDonDangXuLy = new DataGridView();
            tpChinhSuaMon = new TabPage();
            grpChinhSuaMon = new GroupBox();
            btnChonAnh = new Button();
            txtDuongDanAnh = new TextBox();
            lblDuongDanAnh = new Label();
            btnXoaMon = new Button();
            btnThemMon = new Button();
            btnLuuMon = new Button();
            txtMoTaMon = new TextBox();
            txtGiaTien = new TextBox();
            txtTenMon = new TextBox();
            lblMoTaMon = new Label();
            lblGiaTien = new Label();
            lblTenMon = new Label();
            dgvMonAn = new DataGridView();
            tabKhachHang = new TabPage();
            grpKhachHang = new GroupBox();
            btnXemChiTietKhachHang = new Button();
            txtEmailKhachHang = new TextBox();
            txtSdtKhachHang = new TextBox();
            txtTenKhachHang = new TextBox();
            lblEmailKhachHang = new Label();
            lblSdtKhachHang = new Label();
            lblTenKhachHang = new Label();
            dgvKhachHang = new DataGridView();
            txtTimKhachHang = new TextBox();
            lblTimKhachHang = new Label();
            pnlHeader.SuspendLayout();
            tabAdmin.SuspendLayout();
            tpXacNhanDon.SuspendLayout();
            grpChiTietDonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
            tpDonDangXuLy.SuspendLayout();
            grpXuLyDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonDangXuLy).BeginInit();
            tpChinhSuaMon.SuspendLayout();
            grpChinhSuaMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            tabKhachHang.SuspendLayout();
            grpKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.SteelBlue;
            pnlHeader.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1182, 73);
            pnlHeader.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangXuat.Location = new Point(994, 4);
            btnDangXuat.Margin = new Padding(3, 4, 3, 4);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(184, 57);
            btnDangXuat.TabIndex = 2;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(14, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(282, 31);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "BẢNG ĐIỀU KHIỂN ADMIN";
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tpXacNhanDon);
            tabAdmin.Controls.Add(tpDonDangXuLy);
            tabAdmin.Controls.Add(tpChinhSuaMon);
            tabAdmin.Controls.Add(tabKhachHang);
            tabAdmin.Dock = DockStyle.Fill;
            tabAdmin.Location = new Point(0, 73);
            tabAdmin.Margin = new Padding(3, 4, 3, 4);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(1182, 742);
            tabAdmin.TabIndex = 1;
            // 
            // tpXacNhanDon
            // 
            tpXacNhanDon.Controls.Add(grpChiTietDonHang);
            tpXacNhanDon.Controls.Add(dgvDonHang);
            tpXacNhanDon.Location = new Point(4, 29);
            tpXacNhanDon.Margin = new Padding(3, 4, 3, 4);
            tpXacNhanDon.Name = "tpXacNhanDon";
            tpXacNhanDon.Padding = new Padding(3, 4, 3, 4);
            tpXacNhanDon.Size = new Size(1174, 709);
            tpXacNhanDon.TabIndex = 0;
            tpXacNhanDon.Text = "Đơn chờ xác nhận";
            tpXacNhanDon.UseVisualStyleBackColor = true;
            // 
            // grpChiTietDonHang
            // 
            grpChiTietDonHang.Controls.Add(btnTuChoi);
            grpChiTietDonHang.Controls.Add(btnXacNhan);
            grpChiTietDonHang.Controls.Add(txtTrangThaiDon);
            grpChiTietDonHang.Controls.Add(txtDanhSachMon);
            grpChiTietDonHang.Controls.Add(txtKhachHang);
            grpChiTietDonHang.Controls.Add(txtMaDon);
            grpChiTietDonHang.Controls.Add(lblTrangThaiDon);
            grpChiTietDonHang.Controls.Add(lblDanhSachMon);
            grpChiTietDonHang.Controls.Add(lblKhachHang);
            grpChiTietDonHang.Controls.Add(lblMaDon);
            grpChiTietDonHang.Location = new Point(746, 8);
            grpChiTietDonHang.Margin = new Padding(3, 4, 3, 4);
            grpChiTietDonHang.Name = "grpChiTietDonHang";
            grpChiTietDonHang.Padding = new Padding(3, 4, 3, 4);
            grpChiTietDonHang.Size = new Size(417, 685);
            grpChiTietDonHang.TabIndex = 1;
            grpChiTietDonHang.TabStop = false;
            grpChiTietDonHang.Text = "Chi tiết & Xác nhận đơn hàng";
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.LightCoral;
            btnTuChoi.Font = new Font("Segoe UI", 10.2F);
            btnTuChoi.Location = new Point(256, 553);
            btnTuChoi.Margin = new Padding(3, 4, 3, 4);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(154, 105);
            btnTuChoi.TabIndex = 9;
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;
            btnTuChoi.Click += btnTuChoi_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.LightGreen;
            btnXacNhan.Font = new Font("Segoe UI", 10.2F);
            btnXacNhan.Location = new Point(27, 553);
            btnXacNhan.Margin = new Padding(3, 4, 3, 4);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(154, 105);
            btnXacNhan.TabIndex = 8;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // txtTrangThaiDon
            // 
            txtTrangThaiDon.Font = new Font("Segoe UI", 10.2F);
            txtTrangThaiDon.Location = new Point(26, 472);
            txtTrangThaiDon.Margin = new Padding(3, 4, 3, 4);
            txtTrangThaiDon.Name = "txtTrangThaiDon";
            txtTrangThaiDon.ReadOnly = true;
            txtTrangThaiDon.Size = new Size(383, 30);
            txtTrangThaiDon.TabIndex = 7;
            // 
            // txtDanhSachMon
            // 
            txtDanhSachMon.Font = new Font("Segoe UI", 10.2F);
            txtDanhSachMon.Location = new Point(27, 283);
            txtDanhSachMon.Margin = new Padding(3, 4, 3, 4);
            txtDanhSachMon.Multiline = true;
            txtDanhSachMon.Name = "txtDanhSachMon";
            txtDanhSachMon.ReadOnly = true;
            txtDanhSachMon.ScrollBars = ScrollBars.Vertical;
            txtDanhSachMon.Size = new Size(382, 121);
            txtDanhSachMon.TabIndex = 6;
            // 
            // txtKhachHang
            // 
            txtKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtKhachHang.Location = new Point(27, 181);
            txtKhachHang.Margin = new Padding(3, 4, 3, 4);
            txtKhachHang.Name = "txtKhachHang";
            txtKhachHang.ReadOnly = true;
            txtKhachHang.Size = new Size(382, 30);
            txtKhachHang.TabIndex = 5;
            // 
            // txtMaDon
            // 
            txtMaDon.Font = new Font("Segoe UI", 10.2F);
            txtMaDon.Location = new Point(26, 80);
            txtMaDon.Margin = new Padding(3, 4, 3, 4);
            txtMaDon.Name = "txtMaDon";
            txtMaDon.ReadOnly = true;
            txtMaDon.Size = new Size(383, 30);
            txtMaDon.TabIndex = 4;
            // 
            // lblTrangThaiDon
            // 
            lblTrangThaiDon.AutoSize = true;
            lblTrangThaiDon.Font = new Font("Segoe UI", 10.2F);
            lblTrangThaiDon.Location = new Point(27, 443);
            lblTrangThaiDon.Name = "lblTrangThaiDon";
            lblTrangThaiDon.Size = new Size(91, 23);
            lblTrangThaiDon.TabIndex = 3;
            lblTrangThaiDon.Text = "Trạng thái:";
            // 
            // lblDanhSachMon
            // 
            lblDanhSachMon.AutoSize = true;
            lblDanhSachMon.Font = new Font("Segoe UI", 10.2F);
            lblDanhSachMon.Location = new Point(26, 253);
            lblDanhSachMon.Name = "lblDanhSachMon";
            lblDanhSachMon.Size = new Size(158, 23);
            lblDanhSachMon.TabIndex = 2;
            lblDanhSachMon.Text = "Danh sách món ăn:";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblKhachHang.Location = new Point(27, 152);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(168, 23);
            lblKhachHang.TabIndex = 1;
            lblKhachHang.Text = "Tên / ID khách hàng:";
            // 
            // lblMaDon
            // 
            lblMaDon.AutoSize = true;
            lblMaDon.Font = new Font("Segoe UI", 10.2F);
            lblMaDon.Location = new Point(27, 51);
            lblMaDon.Name = "lblMaDon";
            lblMaDon.Size = new Size(73, 23);
            lblMaDon.TabIndex = 0;
            lblMaDon.Text = "Mã đơn:";
            // 
            // dgvDonHang
            // 
            dgvDonHang.AllowUserToAddRows = false;
            dgvDonHang.AllowUserToDeleteRows = false;
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonHang.Location = new Point(9, 8);
            dgvDonHang.Margin = new Padding(3, 4, 3, 4);
            dgvDonHang.Name = "dgvDonHang";
            dgvDonHang.ReadOnly = true;
            dgvDonHang.RowHeadersWidth = 51;
            dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonHang.Size = new Size(730, 685);
            dgvDonHang.TabIndex = 0;
            dgvDonHang.CellClick += dgvDonHang_CellClick;
            // 
            // tpDonDangXuLy
            // 
            tpDonDangXuLy.Controls.Add(grpXuLyDon);
            tpDonDangXuLy.Controls.Add(dgvDonDangXuLy);
            tpDonDangXuLy.Location = new Point(4, 29);
            tpDonDangXuLy.Margin = new Padding(3, 4, 3, 4);
            tpDonDangXuLy.Name = "tpDonDangXuLy";
            tpDonDangXuLy.Padding = new Padding(3, 4, 3, 4);
            tpDonDangXuLy.Size = new Size(1174, 709);
            tpDonDangXuLy.TabIndex = 1;
            tpDonDangXuLy.Text = "Đơn hàng đang xử lý";
            tpDonDangXuLy.UseVisualStyleBackColor = true;
            // 
            // grpXuLyDon
            // 
            grpXuLyDon.Controls.Add(btnHuyDon);
            grpXuLyDon.Controls.Add(btnHoanThanh);
            grpXuLyDon.Controls.Add(btnGiaoHang);
            grpXuLyDon.Controls.Add(txtTrangThaiXuLy);
            grpXuLyDon.Controls.Add(txtDanhSachMonXuLy);
            grpXuLyDon.Controls.Add(txtDiaChiXuLy);
            grpXuLyDon.Controls.Add(txtKhachHangXuLy);
            grpXuLyDon.Controls.Add(txtMaDonXuLy);
            grpXuLyDon.Controls.Add(lblTrangThaiXuLy);
            grpXuLyDon.Controls.Add(lblDanhSachMonXuLy);
            grpXuLyDon.Controls.Add(lblDiaChiXuLy);
            grpXuLyDon.Controls.Add(lblKhachHangXuLy);
            grpXuLyDon.Controls.Add(lblMaDonXuLy);
            grpXuLyDon.Location = new Point(746, 8);
            grpXuLyDon.Margin = new Padding(3, 4, 3, 4);
            grpXuLyDon.Name = "grpXuLyDon";
            grpXuLyDon.Padding = new Padding(3, 4, 3, 4);
            grpXuLyDon.Size = new Size(417, 685);
            grpXuLyDon.TabIndex = 1;
            grpXuLyDon.TabStop = false;
            grpXuLyDon.Text = "Cập nhật tiến độ đơn hàng";
            // 
            // btnHuyDon
            // 
            btnHuyDon.BackColor = Color.LightCoral;
            btnHuyDon.Enabled = false;
            btnHuyDon.Font = new Font("Segoe UI", 10.2F);
            btnHuyDon.Location = new Point(281, 553);
            btnHuyDon.Margin = new Padding(3, 4, 3, 4);
            btnHuyDon.Name = "btnHuyDon";
            btnHuyDon.Size = new Size(119, 105);
            btnHuyDon.TabIndex = 12;
            btnHuyDon.Text = "Hủy đơn";
            btnHuyDon.UseVisualStyleBackColor = false;
            btnHuyDon.Click += btnHuyDon_Click;
            // 
            // btnHoanThanh
            // 
            btnHoanThanh.BackColor = Color.LightGreen;
            btnHoanThanh.Font = new Font("Segoe UI", 10.2F);
            btnHoanThanh.Location = new Point(151, 553);
            btnHoanThanh.Margin = new Padding(3, 4, 3, 4);
            btnHoanThanh.Name = "btnHoanThanh";
            btnHoanThanh.Size = new Size(119, 105);
            btnHoanThanh.TabIndex = 11;
            btnHoanThanh.Text = "Hoàn thành";
            btnHoanThanh.UseVisualStyleBackColor = false;
            btnHoanThanh.Click += btnHoanThanh_Click;
            // 
            // btnGiaoHang
            // 
            btnGiaoHang.BackColor = Color.Khaki;
            btnGiaoHang.Font = new Font("Segoe UI", 10.2F);
            btnGiaoHang.Location = new Point(21, 553);
            btnGiaoHang.Margin = new Padding(3, 4, 3, 4);
            btnGiaoHang.Name = "btnGiaoHang";
            btnGiaoHang.Size = new Size(119, 105);
            btnGiaoHang.TabIndex = 10;
            btnGiaoHang.Text = "Đang giao";
            btnGiaoHang.UseVisualStyleBackColor = false;
            btnGiaoHang.Click += btnGiaoHang_Click;
            // 
            // txtTrangThaiXuLy
            // 
            txtTrangThaiXuLy.Font = new Font("Segoe UI", 10.2F);
            txtTrangThaiXuLy.Location = new Point(26, 493);
            txtTrangThaiXuLy.Margin = new Padding(3, 4, 3, 4);
            txtTrangThaiXuLy.Name = "txtTrangThaiXuLy";
            txtTrangThaiXuLy.ReadOnly = true;
            txtTrangThaiXuLy.Size = new Size(383, 30);
            txtTrangThaiXuLy.TabIndex = 9;
            // 
            // txtDanhSachMonXuLy
            // 
            txtDanhSachMonXuLy.Font = new Font("Segoe UI", 10.2F);
            txtDanhSachMonXuLy.Location = new Point(27, 344);
            txtDanhSachMonXuLy.Margin = new Padding(3, 4, 3, 4);
            txtDanhSachMonXuLy.Multiline = true;
            txtDanhSachMonXuLy.Name = "txtDanhSachMonXuLy";
            txtDanhSachMonXuLy.ReadOnly = true;
            txtDanhSachMonXuLy.ScrollBars = ScrollBars.Vertical;
            txtDanhSachMonXuLy.Size = new Size(382, 100);
            txtDanhSachMonXuLy.TabIndex = 8;
            // 
            // txtDiaChiXuLy
            // 
            txtDiaChiXuLy.Font = new Font("Segoe UI", 10.2F);
            txtDiaChiXuLy.Location = new Point(27, 256);
            txtDiaChiXuLy.Margin = new Padding(3, 4, 3, 4);
            txtDiaChiXuLy.Name = "txtDiaChiXuLy";
            txtDiaChiXuLy.ReadOnly = true;
            txtDiaChiXuLy.Size = new Size(382, 30);
            txtDiaChiXuLy.TabIndex = 7;
            // 
            // txtKhachHangXuLy
            // 
            txtKhachHangXuLy.Font = new Font("Segoe UI", 10.2F);
            txtKhachHangXuLy.Location = new Point(27, 168);
            txtKhachHangXuLy.Margin = new Padding(3, 4, 3, 4);
            txtKhachHangXuLy.Name = "txtKhachHangXuLy";
            txtKhachHangXuLy.ReadOnly = true;
            txtKhachHangXuLy.Size = new Size(382, 30);
            txtKhachHangXuLy.TabIndex = 6;
            // 
            // txtMaDonXuLy
            // 
            txtMaDonXuLy.Font = new Font("Segoe UI", 10.2F);
            txtMaDonXuLy.Location = new Point(26, 80);
            txtMaDonXuLy.Margin = new Padding(3, 4, 3, 4);
            txtMaDonXuLy.Name = "txtMaDonXuLy";
            txtMaDonXuLy.ReadOnly = true;
            txtMaDonXuLy.Size = new Size(383, 30);
            txtMaDonXuLy.TabIndex = 5;
            // 
            // lblTrangThaiXuLy
            // 
            lblTrangThaiXuLy.AutoSize = true;
            lblTrangThaiXuLy.Font = new Font("Segoe UI", 10.2F);
            lblTrangThaiXuLy.Location = new Point(27, 464);
            lblTrangThaiXuLy.Name = "lblTrangThaiXuLy";
            lblTrangThaiXuLy.Size = new Size(153, 23);
            lblTrangThaiXuLy.TabIndex = 4;
            lblTrangThaiXuLy.Text = "Trạng thái hiện tại:";
            // 
            // lblDanhSachMonXuLy
            // 
            lblDanhSachMonXuLy.AutoSize = true;
            lblDanhSachMonXuLy.Font = new Font("Segoe UI", 10.2F);
            lblDanhSachMonXuLy.Location = new Point(26, 315);
            lblDanhSachMonXuLy.Name = "lblDanhSachMonXuLy";
            lblDanhSachMonXuLy.Size = new Size(158, 23);
            lblDanhSachMonXuLy.TabIndex = 3;
            lblDanhSachMonXuLy.Text = "Danh sách món ăn:";
            // 
            // lblDiaChiXuLy
            // 
            lblDiaChiXuLy.AutoSize = true;
            lblDiaChiXuLy.Font = new Font("Segoe UI", 10.2F);
            lblDiaChiXuLy.Location = new Point(27, 227);
            lblDiaChiXuLy.Name = "lblDiaChiXuLy";
            lblDiaChiXuLy.Size = new Size(104, 23);
            lblDiaChiXuLy.TabIndex = 2;
            lblDiaChiXuLy.Text = "Địa chỉ giao:";
            // 
            // lblKhachHangXuLy
            // 
            lblKhachHangXuLy.AutoSize = true;
            lblKhachHangXuLy.Font = new Font("Segoe UI", 10.2F);
            lblKhachHangXuLy.Location = new Point(27, 139);
            lblKhachHangXuLy.Name = "lblKhachHangXuLy";
            lblKhachHangXuLy.Size = new Size(145, 23);
            lblKhachHangXuLy.TabIndex = 1;
            lblKhachHangXuLy.Text = "Khách hàng & SĐT:";
            // 
            // lblMaDonXuLy
            // 
            lblMaDonXuLy.AutoSize = true;
            lblMaDonXuLy.Font = new Font("Segoe UI", 10.2F);
            lblMaDonXuLy.Location = new Point(27, 51);
            lblMaDonXuLy.Name = "lblMaDonXuLy";
            lblMaDonXuLy.Size = new Size(73, 23);
            lblMaDonXuLy.TabIndex = 0;
            lblMaDonXuLy.Text = "Mã đơn:";
            // 
            // dgvDonDangXuLy
            // 
            dgvDonDangXuLy.AllowUserToAddRows = false;
            dgvDonDangXuLy.AllowUserToDeleteRows = false;
            dgvDonDangXuLy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonDangXuLy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonDangXuLy.Location = new Point(9, 8);
            dgvDonDangXuLy.Margin = new Padding(3, 4, 3, 4);
            dgvDonDangXuLy.Name = "dgvDonDangXuLy";
            dgvDonDangXuLy.ReadOnly = true;
            dgvDonDangXuLy.RowHeadersWidth = 51;
            dgvDonDangXuLy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonDangXuLy.Size = new Size(730, 685);
            dgvDonDangXuLy.TabIndex = 0;
            dgvDonDangXuLy.CellClick += dgvDonDangXuLy_CellClick;
            // 
            // tpChinhSuaMon
            // 
            tpChinhSuaMon.Controls.Add(grpChinhSuaMon);
            tpChinhSuaMon.Controls.Add(dgvMonAn);
            tpChinhSuaMon.Location = new Point(4, 29);
            tpChinhSuaMon.Margin = new Padding(3, 4, 3, 4);
            tpChinhSuaMon.Name = "tpChinhSuaMon";
            tpChinhSuaMon.Padding = new Padding(3, 4, 3, 4);
            tpChinhSuaMon.Size = new Size(1174, 709);
            tpChinhSuaMon.TabIndex = 2;
            tpChinhSuaMon.Text = "Chỉnh sửa thực đơn";
            tpChinhSuaMon.UseVisualStyleBackColor = true;
            // 
            // grpChinhSuaMon
            // 
            grpChinhSuaMon.Controls.Add(btnChonAnh);
            grpChinhSuaMon.Controls.Add(txtDuongDanAnh);
            grpChinhSuaMon.Controls.Add(lblDuongDanAnh);
            grpChinhSuaMon.Controls.Add(btnXoaMon);
            grpChinhSuaMon.Controls.Add(btnThemMon);
            grpChinhSuaMon.Controls.Add(btnLuuMon);
            grpChinhSuaMon.Controls.Add(txtMoTaMon);
            grpChinhSuaMon.Controls.Add(txtGiaTien);
            grpChinhSuaMon.Controls.Add(txtTenMon);
            grpChinhSuaMon.Controls.Add(lblMoTaMon);
            grpChinhSuaMon.Controls.Add(lblGiaTien);
            grpChinhSuaMon.Controls.Add(lblTenMon);
            grpChinhSuaMon.Location = new Point(744, 11);
            grpChinhSuaMon.Margin = new Padding(3, 4, 3, 4);
            grpChinhSuaMon.Name = "grpChinhSuaMon";
            grpChinhSuaMon.Padding = new Padding(3, 4, 3, 4);
            grpChinhSuaMon.Size = new Size(419, 685);
            grpChinhSuaMon.TabIndex = 1;
            grpChinhSuaMon.TabStop = false;
            grpChinhSuaMon.Text = "Thông tin món trong thực đơn";
            // 
            // btnChonAnh
            // 
            btnChonAnh.Location = new Point(318, 511);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(94, 29);
            btnChonAnh.TabIndex = 12;
            btnChonAnh.Text = "Chọn ảnh...";
            btnChonAnh.UseVisualStyleBackColor = true;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // txtDuongDanAnh
            // 
            txtDuongDanAnh.Location = new Point(25, 478);
            txtDuongDanAnh.Name = "txtDuongDanAnh";
            txtDuongDanAnh.Size = new Size(387, 27);
            txtDuongDanAnh.TabIndex = 11;
            // 
            // lblDuongDanAnh
            // 
            lblDuongDanAnh.AutoSize = true;
            lblDuongDanAnh.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDuongDanAnh.Location = new Point(25, 455);
            lblDuongDanAnh.Name = "lblDuongDanAnh";
            lblDuongDanAnh.Size = new Size(134, 23);
            lblDuongDanAnh.TabIndex = 10;
            lblDuongDanAnh.Text = "Đường dẫn ảnh:";
            // 
            // btnXoaMon
            // 
            btnXoaMon.BackColor = Color.LightCoral;
            btnXoaMon.Font = new Font("Segoe UI", 10.2F);
            btnXoaMon.Location = new Point(281, 570);
            btnXoaMon.Margin = new Padding(3, 4, 3, 4);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(119, 105);
            btnXoaMon.TabIndex = 9;
            btnXoaMon.Text = "Xóa món";
            btnXoaMon.UseVisualStyleBackColor = false;
            btnXoaMon.Click += btnXoaMon_Click;
            // 
            // btnThemMon
            // 
            btnThemMon.BackColor = Color.LightGreen;
            btnThemMon.Font = new Font("Segoe UI", 10.2F);
            btnThemMon.Location = new Point(21, 570);
            btnThemMon.Margin = new Padding(3, 4, 3, 4);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(119, 105);
            btnThemMon.TabIndex = 8;
            btnThemMon.Text = "Thêm món";
            btnThemMon.UseVisualStyleBackColor = false;
            btnThemMon.Click += btnThemMon_Click;
            // 
            // btnLuuMon
            // 
            btnLuuMon.BackColor = Color.LightSkyBlue;
            btnLuuMon.Font = new Font("Segoe UI", 10.2F);
            btnLuuMon.ForeColor = SystemColors.ActiveCaptionText;
            btnLuuMon.Location = new Point(151, 570);
            btnLuuMon.Margin = new Padding(3, 4, 3, 4);
            btnLuuMon.Name = "btnLuuMon";
            btnLuuMon.Size = new Size(119, 105);
            btnLuuMon.TabIndex = 7;
            btnLuuMon.Text = "Lưu sửa";
            btnLuuMon.UseVisualStyleBackColor = false;
            btnLuuMon.Click += btnLuuMon_Click;
            // 
            // txtMoTaMon
            // 
            txtMoTaMon.Font = new Font("Segoe UI", 10.2F);
            txtMoTaMon.Location = new Point(25, 284);
            txtMoTaMon.Margin = new Padding(3, 4, 3, 4);
            txtMoTaMon.Multiline = true;
            txtMoTaMon.Name = "txtMoTaMon";
            txtMoTaMon.ScrollBars = ScrollBars.Vertical;
            txtMoTaMon.Size = new Size(387, 152);
            txtMoTaMon.TabIndex = 6;
            // 
            // txtGiaTien
            // 
            txtGiaTien.Font = new Font("Segoe UI", 10.2F);
            txtGiaTien.Location = new Point(25, 183);
            txtGiaTien.Margin = new Padding(3, 4, 3, 4);
            txtGiaTien.Name = "txtGiaTien";
            txtGiaTien.Size = new Size(387, 30);
            txtGiaTien.TabIndex = 5;
            // 
            // txtTenMon
            // 
            txtTenMon.Font = new Font("Segoe UI", 10.2F);
            txtTenMon.Location = new Point(25, 81);
            txtTenMon.Margin = new Padding(3, 4, 3, 4);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(387, 30);
            txtTenMon.TabIndex = 4;
            // 
            // lblMoTaMon
            // 
            lblMoTaMon.AutoSize = true;
            lblMoTaMon.Font = new Font("Segoe UI", 10.2F);
            lblMoTaMon.Location = new Point(25, 255);
            lblMoTaMon.Name = "lblMoTaMon";
            lblMoTaMon.Size = new Size(99, 23);
            lblMoTaMon.TabIndex = 2;
            lblMoTaMon.Text = "Mô tả món:";
            // 
            // lblGiaTien
            // 
            lblGiaTien.AutoSize = true;
            lblGiaTien.Font = new Font("Segoe UI", 10.2F);
            lblGiaTien.Location = new Point(25, 153);
            lblGiaTien.Name = "lblGiaTien";
            lblGiaTien.Size = new Size(124, 23);
            lblGiaTien.TabIndex = 1;
            lblGiaTien.Text = "Giá tiền (VNĐ):";
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Font = new Font("Segoe UI", 10.2F);
            lblTenMon.Location = new Point(25, 52);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(80, 23);
            lblTenMon.TabIndex = 0;
            lblTenMon.Text = "Tên món:";
            // 
            // dgvMonAn
            // 
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AllowUserToDeleteRows = false;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Location = new Point(7, 11);
            dgvMonAn.Margin = new Padding(3, 4, 3, 4);
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.RowHeadersWidth = 51;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.Size = new Size(730, 685);
            dgvMonAn.TabIndex = 0;
            dgvMonAn.CellClick += dgvMonAn_CellClick;
            // 
            // tabKhachHang
            // 
            tabKhachHang.Controls.Add(grpKhachHang);
            tabKhachHang.Controls.Add(dgvKhachHang);
            tabKhachHang.Controls.Add(txtTimKhachHang);
            tabKhachHang.Controls.Add(lblTimKhachHang);
            tabKhachHang.Location = new Point(4, 29);
            tabKhachHang.Margin = new Padding(3, 4, 3, 4);
            tabKhachHang.Name = "tabKhachHang";
            tabKhachHang.Padding = new Padding(3, 4, 3, 4);
            tabKhachHang.Size = new Size(1174, 709);
            tabKhachHang.TabIndex = 3;
            tabKhachHang.Text = "Quản lý khách hàng";
            tabKhachHang.UseVisualStyleBackColor = true;
            // 
            // grpKhachHang
            // 
            grpKhachHang.Controls.Add(btnXemChiTietKhachHang);
            grpKhachHang.Controls.Add(txtEmailKhachHang);
            grpKhachHang.Controls.Add(txtSdtKhachHang);
            grpKhachHang.Controls.Add(txtTenKhachHang);
            grpKhachHang.Controls.Add(lblEmailKhachHang);
            grpKhachHang.Controls.Add(lblSdtKhachHang);
            grpKhachHang.Controls.Add(lblTenKhachHang);
            grpKhachHang.Location = new Point(746, 8);
            grpKhachHang.Margin = new Padding(3, 4, 3, 4);
            grpKhachHang.Name = "grpKhachHang";
            grpKhachHang.Padding = new Padding(3, 4, 3, 4);
            grpKhachHang.Size = new Size(417, 685);
            grpKhachHang.TabIndex = 3;
            grpKhachHang.TabStop = false;
            grpKhachHang.Text = "Thông tin khách hàng";
            // 
            // btnXemChiTietKhachHang
            // 
            btnXemChiTietKhachHang.BackColor = Color.LightSkyBlue;
            btnXemChiTietKhachHang.Enabled = false;
            btnXemChiTietKhachHang.Font = new Font("Segoe UI", 10.2F);
            btnXemChiTietKhachHang.Location = new Point(27, 492);
            btnXemChiTietKhachHang.Margin = new Padding(3, 4, 3, 4);
            btnXemChiTietKhachHang.Name = "btnXemChiTietKhachHang";
            btnXemChiTietKhachHang.Size = new Size(382, 105);
            btnXemChiTietKhachHang.TabIndex = 6;
            btnXemChiTietKhachHang.Text = "Xem chi tiết khách hàng";
            btnXemChiTietKhachHang.UseVisualStyleBackColor = false;
            btnXemChiTietKhachHang.Click += btnXemChiTietKhachHang_Click;
            // 
            // txtEmailKhachHang
            // 
            txtEmailKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtEmailKhachHang.Location = new Point(27, 283);
            txtEmailKhachHang.Margin = new Padding(3, 4, 3, 4);
            txtEmailKhachHang.Name = "txtEmailKhachHang";
            txtEmailKhachHang.ReadOnly = true;
            txtEmailKhachHang.Size = new Size(382, 30);
            txtEmailKhachHang.TabIndex = 5;
            // 
            // txtSdtKhachHang
            // 
            txtSdtKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtSdtKhachHang.Location = new Point(27, 181);
            txtSdtKhachHang.Margin = new Padding(3, 4, 3, 4);
            txtSdtKhachHang.Name = "txtSdtKhachHang";
            txtSdtKhachHang.ReadOnly = true;
            txtSdtKhachHang.Size = new Size(382, 30);
            txtSdtKhachHang.TabIndex = 3;
            // 
            // txtTenKhachHang
            // 
            txtTenKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtTenKhachHang.Location = new Point(26, 80);
            txtTenKhachHang.Margin = new Padding(3, 4, 3, 4);
            txtTenKhachHang.Name = "txtTenKhachHang";
            txtTenKhachHang.ReadOnly = true;
            txtTenKhachHang.Size = new Size(383, 30);
            txtTenKhachHang.TabIndex = 1;
            // 
            // lblEmailKhachHang
            // 
            lblEmailKhachHang.AutoSize = true;
            lblEmailKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblEmailKhachHang.Location = new Point(27, 253);
            lblEmailKhachHang.Name = "lblEmailKhachHang";
            lblEmailKhachHang.Size = new Size(55, 23);
            lblEmailKhachHang.TabIndex = 4;
            lblEmailKhachHang.Text = "Email:";
            // 
            // lblSdtKhachHang
            // 
            lblSdtKhachHang.AutoSize = true;
            lblSdtKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblSdtKhachHang.Location = new Point(27, 152);
            lblSdtKhachHang.Name = "lblSdtKhachHang";
            lblSdtKhachHang.Size = new Size(115, 23);
            lblSdtKhachHang.TabIndex = 2;
            lblSdtKhachHang.Text = "Số điện thoại:";
            // 
            // lblTenKhachHang
            // 
            lblTenKhachHang.AutoSize = true;
            lblTenKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblTenKhachHang.Location = new Point(27, 51);
            lblTenKhachHang.Name = "lblTenKhachHang";
            lblTenKhachHang.Size = new Size(134, 23);
            lblTenKhachHang.TabIndex = 0;
            lblTenKhachHang.Text = "Tên khách hàng:";
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.Location = new Point(9, 49);
            dgvKhachHang.Margin = new Padding(3, 4, 3, 4);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(730, 644);
            dgvKhachHang.TabIndex = 2;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // txtTimKhachHang
            // 
            txtTimKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtTimKhachHang.Location = new Point(204, 11);
            txtTimKhachHang.Margin = new Padding(3, 4, 3, 4);
            txtTimKhachHang.Name = "txtTimKhachHang";
            txtTimKhachHang.PlaceholderText = "Nhập tên hoặc số điện thoại...";
            txtTimKhachHang.Size = new Size(535, 30);
            txtTimKhachHang.TabIndex = 1;
            txtTimKhachHang.TextChanged += txtTimKhachHang_TextChanged;
            // 
            // lblTimKhachHang
            // 
            lblTimKhachHang.AutoSize = true;
            lblTimKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblTimKhachHang.Location = new Point(9, 14);
            lblTimKhachHang.Name = "lblTimKhachHang";
            lblTimKhachHang.Size = new Size(189, 23);
            lblTimKhachHang.TabIndex = 0;
            lblTimKhachHang.Text = "Tìm theo tên hoặc SĐT:";
            // 
            // OrderManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 815);
            Controls.Add(tabAdmin);
            Controls.Add(pnlHeader);
            Name = "OrderManagementForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hệ thống Quản trị - Admin";
            Load += FormGiaoDienAdmin_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabAdmin.ResumeLayout(false);
            tpXacNhanDon.ResumeLayout(false);
            grpChiTietDonHang.ResumeLayout(false);
            grpChiTietDonHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
            tpDonDangXuLy.ResumeLayout(false);
            grpXuLyDon.ResumeLayout(false);
            grpXuLyDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonDangXuLy).EndInit();
            tpChinhSuaMon.ResumeLayout(false);
            grpChinhSuaMon.ResumeLayout(false);
            grpChinhSuaMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            tabKhachHang.ResumeLayout(false);
            tabKhachHang.PerformLayout();
            grpKhachHang.ResumeLayout(false);
            grpKhachHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Button btnDangXuat;
        private TabControl tabAdmin;
        private TabPage tpXacNhanDon;
        private TabPage tpDonDangXuLy;
        private TabPage tpChinhSuaMon;
        private GroupBox grpChiTietDonHang;
        private DataGridView dgvDonHang;
        private Button btnTuChoi;
        private Button btnXacNhan;
        private TextBox txtTrangThaiDon;
        private TextBox txtDanhSachMon;
        private TextBox txtKhachHang;
        private TextBox txtMaDon;
        private Label lblTrangThaiDon;
        private Label lblDanhSachMon;
        private Label lblKhachHang;
        private Label lblMaDon;
        private GroupBox grpXuLyDon;
        private DataGridView dgvDonDangXuLy;
        private Button btnHuyDon;
        private Button btnHoanThanh;
        private Button btnGiaoHang;
        private TextBox txtTrangThaiXuLy;
        private TextBox txtDanhSachMonXuLy;
        private TextBox txtDiaChiXuLy;
        private TextBox txtKhachHangXuLy;
        private TextBox txtMaDonXuLy;
        private Label lblTrangThaiXuLy;
        private Label lblDanhSachMonXuLy;
        private Label lblDiaChiXuLy;
        private Label lblKhachHangXuLy;
        private Label lblMaDonXuLy;
        private DataGridView dgvMonAn;
        private GroupBox grpChinhSuaMon;
        private Button btnXoaMon;
        private Button btnLuuMon;
        private TextBox txtMoTaMon;
        private TextBox txtGiaTien;
        private TextBox txtTenMon;
        private Label lblMoTaMon;
        private Label lblGiaTien;
        private Label lblTenMon;
        private Button btnThemMon;
        private TabPage tabKhachHang;
        private Label lblTimKhachHang;
        private TextBox txtTimKhachHang;
        private DataGridView dgvKhachHang;
        private GroupBox grpKhachHang;
        private Label lblTenKhachHang;
        private TextBox txtTenKhachHang;
        private Label lblSdtKhachHang;
        private TextBox txtSdtKhachHang;
        private Label lblEmailKhachHang;
        private TextBox txtEmailKhachHang;
        private Button btnXemChiTietKhachHang;
        private Button btnChonAnh;
        private TextBox txtDuongDanAnh;
        private Label lblDuongDanAnh;
    }
}