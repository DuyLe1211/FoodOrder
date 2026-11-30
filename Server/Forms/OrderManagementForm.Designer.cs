namespace Server.Forms
{
    partial class OrderManagementForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            btnDangXuat = new Button();
            lblTieuDe = new Label();
            tabControl1 = new TabControl();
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
            tpChinhSuaMon = new TabPage();
            grpChinhSuaMon = new GroupBox();
            btnThemMon = new Button();
            btnLuuMon = new Button();
            cboTrangThaiMon = new ComboBox();
            txtGiaTien = new TextBox();
            txtTenMon = new TextBox();
            lblTrangThaiMon = new Label();
            lblGiaTien = new Label();
            lblTenMon = new Label();
            dgvMonAn = new DataGridView();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tpXacNhanDon.SuspendLayout();
            grpChiTietDonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).BeginInit();
            tpChinhSuaMon.SuspendLayout();
            grpChinhSuaMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(btnDangXuat);
            panel1.Controls.Add(lblTieuDe);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1034, 55);
            panel1.TabIndex = 0;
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
            lblTieuDe.Location = new Point(3, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(232, 25);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "BẢNG ĐIỀU KHIỂN ADMIN";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tpXacNhanDon);
            tabControl1.Controls.Add(tpChinhSuaMon);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 55);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1034, 556);
            tabControl1.TabIndex = 1;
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
            tpXacNhanDon.Text = "Xác nhận đơn";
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
            grpChiTietDonHang.Text = "Chi tiết & Xử lý đơn hàng";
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
            // tpChinhSuaMon
            // 
            tpChinhSuaMon.Controls.Add(grpChinhSuaMon);
            tpChinhSuaMon.Controls.Add(dgvMonAn);
            tpChinhSuaMon.Location = new Point(4, 24);
            tpChinhSuaMon.Name = "tpChinhSuaMon";
            tpChinhSuaMon.Padding = new Padding(3);
            tpChinhSuaMon.Size = new Size(1026, 528);
            tpChinhSuaMon.TabIndex = 1;
            tpChinhSuaMon.Text = "Chỉnh sửa món để bán";
            tpChinhSuaMon.UseVisualStyleBackColor = true;
            // 
            // grpChinhSuaMon
            // 
            grpChinhSuaMon.Controls.Add(btnThemMon);
            grpChinhSuaMon.Controls.Add(btnLuuMon);
            grpChinhSuaMon.Controls.Add(cboTrangThaiMon);
            grpChinhSuaMon.Controls.Add(txtGiaTien);
            grpChinhSuaMon.Controls.Add(txtTenMon);
            grpChinhSuaMon.Controls.Add(lblTrangThaiMon);
            grpChinhSuaMon.Controls.Add(lblGiaTien);
            grpChinhSuaMon.Controls.Add(lblTenMon);
            grpChinhSuaMon.Location = new Point(651, 8);
            grpChinhSuaMon.Name = "grpChinhSuaMon";
            grpChinhSuaMon.Size = new Size(367, 514);
            grpChinhSuaMon.TabIndex = 1;
            grpChinhSuaMon.TabStop = false;
            grpChinhSuaMon.Text = "Chỉnh sửa thông tin món";
            // 
            // btnThemMon
            // 
            btnThemMon.BackColor = Color.LightGreen;
            btnThemMon.Location = new Point(215, 369);
            btnThemMon.Name = "btnThemMon";
            btnThemMon.Size = new Size(135, 79);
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
            btnLuuMon.Location = new Point(22, 369);
            btnLuuMon.Name = "btnLuuMon";
            btnLuuMon.Size = new Size(135, 79);
            btnLuuMon.TabIndex = 7;
            btnLuuMon.Text = "Lưu";
            btnLuuMon.UseVisualStyleBackColor = false;
            btnLuuMon.Click += btnLuuMon_Click;
            // 
            // cboTrangThaiMon
            // 
            cboTrangThaiMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiMon.Font = new Font("Segoe UI", 10.2F);
            cboTrangThaiMon.FormattingEnabled = true;
            cboTrangThaiMon.Items.AddRange(new object[] { "Còn hàng", "Hết hàng" });
            cboTrangThaiMon.Location = new Point(22, 243);
            cboTrangThaiMon.Name = "cboTrangThaiMon";
            cboTrangThaiMon.Size = new Size(339, 27);
            cboTrangThaiMon.TabIndex = 6;
            // 
            // txtGiaTien
            // 
            txtGiaTien.Font = new Font("Segoe UI", 10.2F);
            txtGiaTien.Location = new Point(22, 152);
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
            // lblTrangThaiMon
            // 
            lblTrangThaiMon.AutoSize = true;
            lblTrangThaiMon.Font = new Font("Segoe UI", 10.2F);
            lblTrangThaiMon.Location = new Point(22, 221);
            lblTrangThaiMon.Name = "lblTrangThaiMon";
            lblTrangThaiMon.Size = new Size(73, 19);
            lblTrangThaiMon.TabIndex = 2;
            lblTrangThaiMon.Text = "Trạng thái:";
            // 
            // lblGiaTien
            // 
            lblGiaTien.AutoSize = true;
            lblGiaTien.Font = new Font("Segoe UI", 10.2F);
            lblGiaTien.Location = new Point(22, 130);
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
            // FormGiaoDienAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 611);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormGiaoDienAdmin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hệ thống Quản trị - Admin";
            Load += FormGiaoDienAdmin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tpXacNhanDon.ResumeLayout(false);
            grpChiTietDonHang.ResumeLayout(false);
            grpChiTietDonHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonHang).EndInit();
            tpChinhSuaMon.ResumeLayout(false);
            grpChinhSuaMon.ResumeLayout(false);
            grpChinhSuaMon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAn).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTieuDe;
        private Button btnDangXuat;
        private TabControl tabControl1;
        private TabPage tpXacNhanDon;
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
        private DataGridView dgvMonAn;
        private GroupBox grpChinhSuaMon;
        private Button btnLuuMon;
        private ComboBox cboTrangThaiMon;
        private TextBox txtGiaTien;
        private TextBox txtTenMon;
        private Label lblTrangThaiMon;
        private Label lblGiaTien;
        private Label lblTenMon;
        private Button btnThemMon;
    }
}
