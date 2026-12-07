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
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.SteelBlue;
            pnlHeader.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1034, 55);
            pnlHeader.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangXuat.Location = new Point(870, 3);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(161, 43);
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
            lblTieuDe.Location = new Point(12, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(232, 25);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "BẢNG ĐIỀU KHIỂN ADMIN";
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tpXacNhanDon);
            tabAdmin.Controls.Add(tpDonDangXuLy);
            tabAdmin.Controls.Add(tpChinhSuaMon);
            tabAdmin.Dock = DockStyle.Fill;
            tabAdmin.Location = new Point(0, 55);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(1034, 556);
            tabAdmin.TabIndex = 1;
            // 
            // tpXacNhanDon
            // 
            tpXacNhanDon.Controls.Add(grpChiTietDonHang);
            tpXacNhanDon.Controls.Add(dgvDonHang);
            tpXacNhanDon.Location = new Point(4, 24);
            tpXacNhanDon.Name = "tpXacNhanDon";
            tpXacNhanDon.Padding = new Padding(3);
            tpXacNhanDon.Size = new Size(1026, 528);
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
            grpChiTietDonHang.Location = new Point(653, 6);
            grpChiTietDonHang.Name = "grpChiTietDonHang";
            grpChiTietDonHang.Size = new Size(365, 514);
            grpChiTietDonHang.TabIndex = 1;
            grpChiTietDonHang.TabStop = false;
            grpChiTietDonHang.Text = "Chi tiết & Xác nhận đơn hàng";
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.LightCoral;
            btnTuChoi.Font = new Font("Segoe UI", 10.2F);
            btnTuChoi.Location = new Point(224, 415);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(135, 79);
            btnTuChoi.TabIndex = 9;
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;
            btnTuChoi.Click += btnTuChoi_Click;
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.LightGreen;
            btnXacNhan.Font = new Font("Segoe UI", 10.2F);
            btnXacNhan.Location = new Point(24, 415);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(135, 79);
            btnXacNhan.TabIndex = 8;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // txtTrangThaiDon
            // 
            txtTrangThaiDon.Font = new Font("Segoe UI", 10.2F);
            txtTrangThaiDon.Location = new Point(23, 354);
            txtTrangThaiDon.Name = "txtTrangThaiDon";
            txtTrangThaiDon.ReadOnly = true;
            txtTrangThaiDon.Size = new Size(336, 26);
            txtTrangThaiDon.TabIndex = 7;
            // 
            // txtDanhSachMon
            // 
            txtDanhSachMon.Font = new Font("Segoe UI", 10.2F);
            txtDanhSachMon.Location = new Point(24, 212);
            txtDanhSachMon.Multiline = true;
            txtDanhSachMon.Name = "txtDanhSachMon";
            txtDanhSachMon.ReadOnly = true;
            txtDanhSachMon.ScrollBars = ScrollBars.Vertical;
            txtDanhSachMon.Size = new Size(335, 92);
            txtDanhSachMon.TabIndex = 6;
            // 
            // txtKhachHang
            // 
            txtKhachHang.Font = new Font("Segoe UI", 10.2F);
            txtKhachHang.Location = new Point(24, 136);
            txtKhachHang.Name = "txtKhachHang";
            txtKhachHang.ReadOnly = true;
            txtKhachHang.Size = new Size(335, 26);
            txtKhachHang.TabIndex = 5;
            // 
            // txtMaDon
            // 
            txtMaDon.Font = new Font("Segoe UI", 10.2F);
            txtMaDon.Location = new Point(23, 60);
            txtMaDon.Name = "txtMaDon";
            txtMaDon.ReadOnly = true;
            txtMaDon.Size = new Size(336, 26);
            txtMaDon.TabIndex = 4;
            // 
            // lblTrangThaiDon
            // 
            lblTrangThaiDon.AutoSize = true;
            lblTrangThaiDon.Font = new Font("Segoe UI", 10.2F);
            lblTrangThaiDon.Location = new Point(24, 332);
            lblTrangThaiDon.Name = "lblTrangThaiDon";
            lblTrangThaiDon.Size = new Size(73, 19);
            lblTrangThaiDon.TabIndex = 3;
            lblTrangThaiDon.Text = "Trạng thái:";
            // 
            // lblDanhSachMon
            // 
            lblDanhSachMon.AutoSize = true;
            lblDanhSachMon.Font = new Font("Segoe UI", 10.2F);
            lblDanhSachMon.Location = new Point(23, 190);
            lblDanhSachMon.Name = "lblDanhSachMon";
            lblDanhSachMon.Size = new Size(127, 19);
            lblDanhSachMon.TabIndex = 2;
            lblDanhSachMon.Text = "Danh sách món ăn:";
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 10.2F);
            lblKhachHang.Location = new Point(24, 114);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(135, 19);
            lblKhachHang.TabIndex = 1;
            lblKhachHang.Text = "Tên / ID khách hàng:";
            // 
            // lblMaDon
            // 
            lblMaDon.AutoSize = true;
            lblMaDon.Font = new Font("Segoe UI", 10.2F);
            lblMaDon.Location = new Point(24, 38);
            lblMaDon.Name = "lblMaDon";
            lblMaDon.Size = new Size(60, 19);
            lblMaDon.TabIndex = 0;
            lblMaDon.Text = "Mã đơn:";
            // 
            // dgvDonHang
            // 
            dgvDonHang.AllowUserToAddRows = false;
            dgvDonHang.AllowUserToDeleteRows = false;
            dgvDonHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonHang.Location = new Point(8, 6);
            dgvDonHang.Name = "dgvDonHang";
            dgvDonHang.ReadOnly = true;
            dgvDonHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonHang.Size = new Size(639, 514);
            dgvDonHang.TabIndex = 0;
            dgvDonHang.CellClick += dgvDonHang_CellClick;
            // 
            // tpDonDangXuLy
            // 
            tpDonDangXuLy.Controls.Add(grpXuLyDon);
            tpDonDangXuLy.Controls.Add(dgvDonDangXuLy);
            tpDonDangXuLy.Location = new Point(4, 24);
            tpDonDangXuLy.Name = "tpDonDangXuLy";
            tpDonDangXuLy.Padding = new Padding(3);
            tpDonDangXuLy.Size = new Size(1026, 528);
            tpDonDangXuLy.TabIndex = 1;
            tpDonDangXuLy.Text = "Đơn hàng đang xử lý";
            tpDonDangXuLy.UseVisualStyleBackColor = true;
            // 
            // grpXuLyDon
            // 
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
            grpXuLyDon.Location = new Point(653, 6);
            grpXuLyDon.Name = "grpXuLyDon";
            grpXuLyDon.Size = new Size(365, 514);
            grpXuLyDon.TabIndex = 1;
            grpXuLyDon.TabStop = false;
            grpXuLyDon.Text = "Cập nhật tiến độ đơn hàng";
            // 
            // btnHoanThanh
            // 
            btnHoanThanh.BackColor = Color.LightGreen;
            btnHoanThanh.Font = new Font("Segoe UI", 10.2F);
            btnHoanThanh.Location = new Point(214, 415);
            btnHoanThanh.Name = "btnHoanThanh";
            btnHoanThanh.Size = new Size(145, 79);
            btnHoanThanh.TabIndex = 11;
            btnHoanThanh.Text = "Hoàn thành";
            btnHoanThanh.UseVisualStyleBackColor = false;
            btnHoanThanh.Click += btnHoanThanh_Click;
            // 
            // btnGiaoHang
            // 
            btnGiaoHang.BackColor = Color.Khaki;
            btnGiaoHang.Font = new Font("Segoe UI", 10.2F);
            btnGiaoHang.Location = new Point(24, 415);
            btnGiaoHang.Name = "btnGiaoHang";
            btnGiaoHang.Size = new Size(145, 79);
            btnGiaoHang.TabIndex = 10;
            btnGiaoHang.Text = "Đang giao";
            btnGiaoHang.UseVisualStyleBackColor = false;
            btnGiaoHang.Click += btnGiaoHang_Click;
            // 
            // txtTrangThaiXuLy
            // 
            txtTrangThaiXuLy.Font = new Font("Segoe UI", 10.2F);
            txtTrangThaiXuLy.Location = new Point(23, 370);
            txtTrangThaiXuLy.Name = "txtTrangThaiXuLy";
            txtTrangThaiXuLy.ReadOnly = true;
            txtTrangThaiXuLy.Size = new Size(336, 26);
            txtTrangThaiXuLy.TabIndex = 9;
            // 
            // txtDanhSachMonXuLy
            // 
            txtDanhSachMonXuLy.Font = new Font("Segoe UI", 10.2F);
            txtDanhSachMonXuLy.Location = new Point(24, 258);
            txtDanhSachMonXuLy.Multiline = true;
            txtDanhSachMonXuLy.Name = "txtDanhSachMonXuLy";
            txtDanhSachMonXuLy.ReadOnly = true;
            txtDanhSachMonXuLy.ScrollBars = ScrollBars.Vertical;
            txtDanhSachMonXuLy.Size = new Size(335, 76);
            txtDanhSachMonXuLy.TabIndex = 8;
            // 
            // txtDiaChiXuLy
            // 
            txtDiaChiXuLy.Font = new Font("Segoe UI", 10.2F);
            txtDiaChiXuLy.Location = new Point(24, 192);
            txtDiaChiXuLy.Name = "txtDiaChiXuLy";
            txtDiaChiXuLy.ReadOnly = true;
            txtDiaChiXuLy.Size = new Size(335, 26);
            txtDiaChiXuLy.TabIndex = 7;
            // 
            // txtKhachHangXuLy
            // 
            txtKhachHangXuLy.Font = new Font("Segoe UI", 10.2F);
            txtKhachHangXuLy.Location = new Point(24, 126);
            txtKhachHangXuLy.Name = "txtKhachHangXuLy";
            txtKhachHangXuLy.ReadOnly = true;
            txtKhachHangXuLy.Size = new Size(335, 26);
            txtKhachHangXuLy.TabIndex = 6;
            // 
            // txtMaDonXuLy
            // 
            txtMaDonXuLy.Font = new Font("Segoe UI", 10.2F);
            txtMaDonXuLy.Location = new Point(23, 60);
            txtMaDonXuLy.Name = "txtMaDonXuLy";
            txtMaDonXuLy.ReadOnly = true;
            txtMaDonXuLy.Size = new Size(336, 26);
            txtMaDonXuLy.TabIndex = 5;
            // 
            // lblTrangThaiXuLy
            // 
            lblTrangThaiXuLy.AutoSize = true;
            lblTrangThaiXuLy.Font = new Font("Segoe UI", 10.2F);
            lblTrangThaiXuLy.Location = new Point(24, 348);
            lblTrangThaiXuLy.Name = "lblTrangThaiXuLy";
            lblTrangThaiXuLy.Size = new Size(125, 19);
            lblTrangThaiXuLy.TabIndex = 4;
            lblTrangThaiXuLy.Text = "Trạng thái hiện tại:";
            // 
            // lblDanhSachMonXuLy
            // 
            lblDanhSachMonXuLy.AutoSize = true;
            lblDanhSachMonXuLy.Font = new Font("Segoe UI", 10.2F);
            lblDanhSachMonXuLy.Location = new Point(23, 236);
            lblDanhSachMonXuLy.Name = "lblDanhSachMonXuLy";
            lblDanhSachMonXuLy.Size = new Size(127, 19);
            lblDanhSachMonXuLy.TabIndex = 3;
            lblDanhSachMonXuLy.Text = "Danh sách món ăn:";
            // 
            // lblDiaChiXuLy
            // 
            lblDiaChiXuLy.AutoSize = true;
            lblDiaChiXuLy.Font = new Font("Segoe UI", 10.2F);
            lblDiaChiXuLy.Location = new Point(24, 170);
            lblDiaChiXuLy.Name = "lblDiaChiXuLy";
            lblDiaChiXuLy.Size = new Size(86, 19);
            lblDiaChiXuLy.TabIndex = 2;
            lblDiaChiXuLy.Text = "Địa chỉ giao:";
            // 
            // lblKhachHangXuLy
            // 
            lblKhachHangXuLy.AutoSize = true;
            lblKhachHangXuLy.Font = new Font("Segoe UI", 10.2F);
            lblKhachHangXuLy.Location = new Point(24, 104);
            lblKhachHangXuLy.Name = "lblKhachHangXuLy";
            lblKhachHangXuLy.Size = new Size(125, 19);
            lblKhachHangXuLy.TabIndex = 1;
            lblKhachHangXuLy.Text = "Khách hàng & SĐT:";
            // 
            // lblMaDonXuLy
            // 
            lblMaDonXuLy.AutoSize = true;
            lblMaDonXuLy.Font = new Font("Segoe UI", 10.2F);
            lblMaDonXuLy.Location = new Point(24, 38);
            lblMaDonXuLy.Name = "lblMaDonXuLy";
            lblMaDonXuLy.Size = new Size(60, 19);
            lblMaDonXuLy.TabIndex = 0;
            lblMaDonXuLy.Text = "Mã đơn:";
            // 
            // dgvDonDangXuLy
            // 
            dgvDonDangXuLy.AllowUserToAddRows = false;
            dgvDonDangXuLy.AllowUserToDeleteRows = false;
            dgvDonDangXuLy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDonDangXuLy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDonDangXuLy.Location = new Point(8, 6);
            dgvDonDangXuLy.Name = "dgvDonDangXuLy";
            dgvDonDangXuLy.ReadOnly = true;
            dgvDonDangXuLy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDonDangXuLy.Size = new Size(639, 514);
            dgvDonDangXuLy.TabIndex = 0;
            dgvDonDangXuLy.CellClick += dgvDonDangXuLy_CellClick;
            // 
            // tpChinhSuaMon
            // 
            tpChinhSuaMon.Controls.Add(grpChinhSuaMon);
            tpChinhSuaMon.Controls.Add(dgvMonAn);
            tpChinhSuaMon.Location = new Point(4, 24);
            tpChinhSuaMon.Name = "tpChinhSuaMon";
            tpChinhSuaMon.Padding = new Padding(3);
            tpChinhSuaMon.Size = new Size(1026, 528);
            tpChinhSuaMon.TabIndex = 2;
            tpChinhSuaMon.Text = "Chỉnh sửa thực đơn";
            tpChinhSuaMon.UseVisualStyleBackColor = true;
            // 
            // grpChinhSuaMon
            // 
            grpChinhSuaMon.Controls.Add(btnXoaMon);
            grpChinhSuaMon.Controls.Add(btnThemMon);
            grpChinhSuaMon.Controls.Add(btnLuuMon);
            grpChinhSuaMon.Controls.Add(txtMoTaMon);
            grpChinhSuaMon.Controls.Add(txtGiaTien);
            grpChinhSuaMon.Controls.Add(txtTenMon);
            grpChinhSuaMon.Controls.Add(lblMoTaMon);
            grpChinhSuaMon.Controls.Add(lblGiaTien);
            grpChinhSuaMon.Controls.Add(lblTenMon);
            grpChinhSuaMon.Location = new Point(651, 8);
            grpChinhSuaMon.Name = "grpChinhSuaMon";
            grpChinhSuaMon.Size = new Size(367, 514);
            grpChinhSuaMon.TabIndex = 1;
            grpChinhSuaMon.TabStop = false;
            grpChinhSuaMon.Text = "Thông tin món trong thực đơn";
            // 
            // btnXoaMon
            // 
            btnXoaMon.BackColor = Color.LightCoral;
            btnXoaMon.Font = new Font("Segoe UI", 10.2F);
            btnXoaMon.Location = new Point(246, 369);
            btnXoaMon.Name = "btnXoaMon";
            btnXoaMon.Size = new Size(104, 79);
            btnXoaMon.TabIndex = 9;
            btnXoaMon.Text = "Xóa món";
            btnXoaMon.UseVisualStyleBackColor = false;
            btnXoaMon.Click += btnXoaMon_Click;
            // 
            // btnThemMon
            // 
            btnThemMon.BackColor = Color.LightGreen;
            btnThemMon.Font = new Font("Segoe UI", 10.2F);
            btnThemMon.Location = new Point(18, 369);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(104, 79);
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
            btnLuuMon.Location = new Point(132, 369);
            btnLuuMon.Name = "btnLuuMon";
            btnLuuMon.Size = new Size(104, 79);
            btnLuuMon.TabIndex = 7;
            btnLuuMon.Text = "Lưu sửa";
            btnLuuMon.UseVisualStyleBackColor = false;
            btnLuuMon.Click += btnLuuMon_Click;
            // 
            // txtMoTaMon
            // 
            txtMoTaMon.Font = new Font("Segoe UI", 10.2F);
            txtMoTaMon.Location = new Point(22, 213);
            txtMoTaMon.Multiline = true;
            txtMoTaMon.Name = "txtMoTaMon";
            txtMoTaMon.ScrollBars = ScrollBars.Vertical;
            txtMoTaMon.Size = new Size(339, 115);
            txtMoTaMon.TabIndex = 6;
            // 
            // txtGiaTien
            // 
            txtGiaTien.Font = new Font("Segoe UI", 10.2F);
            txtGiaTien.Location = new Point(22, 137);
            txtGiaTien.Name = "txtGiaTien";
            txtGiaTien.Size = new Size(339, 26);
            txtGiaTien.TabIndex = 5;
            // 
            // txtTenMon
            // 
            txtTenMon.Font = new Font("Segoe UI", 10.2F);
            txtTenMon.Location = new Point(22, 61);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(339, 26);
            txtTenMon.TabIndex = 4;
            // 
            // lblMoTaMon
            // 
            lblMoTaMon.AutoSize = true;
            lblMoTaMon.Font = new Font("Segoe UI", 10.2F);
            lblMoTaMon.Location = new Point(22, 191);
            lblMoTaMon.Name = "lblMoTaMon";
            lblMoTaMon.Size = new Size(78, 19);
            lblMoTaMon.TabIndex = 2;
            lblMoTaMon.Text = "Mô tả món:";
            // 
            // lblGiaTien
            // 
            lblGiaTien.AutoSize = true;
            lblGiaTien.Font = new Font("Segoe UI", 10.2F);
            lblGiaTien.Location = new Point(22, 115);
            lblGiaTien.Name = "lblGiaTien";
            lblGiaTien.Size = new Size(100, 19);
            lblGiaTien.TabIndex = 1;
            lblGiaTien.Text = "Giá tiền (VNĐ):";
            // 
            // lblTenMon
            // 
            lblTenMon.AutoSize = true;
            lblTenMon.Font = new Font("Segoe UI", 10.2F);
            lblTenMon.Location = new Point(22, 39);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(65, 19);
            lblTenMon.TabIndex = 0;
            lblTenMon.Text = "Tên món:";
            // 
            // dgvMonAn
            // 
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AllowUserToDeleteRows = false;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAn.Location = new Point(6, 8);
            dgvMonAn.Name = "dgvMonAn";
            dgvMonAn.ReadOnly = true;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.Size = new Size(639, 514);
            dgvMonAn.TabIndex = 0;
            dgvMonAn.CellClick += dgvMonAn_CellClick;
            // 
            // OrderManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 611);
            Controls.Add(tabAdmin);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 2, 3, 2);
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
    }
}