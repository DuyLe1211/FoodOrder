namespace Client.Forms
{
    partial class RegisterForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tblRoot = new Client.Controls.BufferedTableLayoutPanel();
            pnlRegisterCard = new Client.Controls.RoundedPanel();
            tblRegisterCard = new Client.Controls.BufferedTableLayoutPanel();
            tblRegisterHeader = new Client.Controls.BufferedTableLayoutPanel();
            pnlRegisterAccentBar = new Client.Controls.RoundedPanel();
            tblRegisterTitleStack = new Client.Controls.BufferedTableLayoutPanel();
            lblTitle = new Label();
            lblSubTitle = new Label();
            pnlRegisterDivider = new Panel();
            tblPhoneNumberGroup = new Client.Controls.BufferedTableLayoutPanel();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new Client.Controls.ModernInputBox();
            lblPhoneNumberError = new Label();
            tblPasswordGroup = new Client.Controls.BufferedTableLayoutPanel();
            lblPassword = new Label();
            tblPasswordInputRow = new Client.Controls.BufferedTableLayoutPanel();
            txtPassword = new Client.Controls.ModernInputBox();
            btnTogglePassword = new Client.Controls.RoundedButton();
            lblPasswordError = new Label();
            tblConfirmPasswordGroup = new Client.Controls.BufferedTableLayoutPanel();
            lblComfirmPassword = new Label();
            tblConfirmPasswordInputRow = new Client.Controls.BufferedTableLayoutPanel();
            txtConfirmPassword = new Client.Controls.ModernInputBox();
            btnToggleConfirmPassword = new Client.Controls.RoundedButton();
            lblConfirmPasswordError = new Label();
            tblNameGroup = new Client.Controls.BufferedTableLayoutPanel();
            lblName = new Label();
            txtName = new Client.Controls.ModernInputBox();
            lblNameError = new Label();
            tblEmailGroup = new Client.Controls.BufferedTableLayoutPanel();
            lblEmail = new Label();
            txtEmail = new Client.Controls.ModernInputBox();
            lblEmailError = new Label();
            btnRegister = new Client.Controls.RoundedButton();
            llbLogIn = new LinkLabel();
            tblRoot.SuspendLayout();
            pnlRegisterCard.SuspendLayout();
            tblRegisterCard.SuspendLayout();
            tblRegisterHeader.SuspendLayout();
            tblRegisterTitleStack.SuspendLayout();
            tblPhoneNumberGroup.SuspendLayout();
            tblPasswordGroup.SuspendLayout();
            tblPasswordInputRow.SuspendLayout();
            tblConfirmPasswordGroup.SuspendLayout();
            tblConfirmPasswordInputRow.SuspendLayout();
            tblNameGroup.SuspendLayout();
            tblEmailGroup.SuspendLayout();
            SuspendLayout();
            //
            // tblRoot
            //
            tblRoot.AutoScroll = true;
            tblRoot.BackColor = Color.FromArgb(239, 236, 230);
            tblRoot.ColumnCount = 3;
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.ColumnStyles.Add(new ColumnStyle());
            tblRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblRoot.Controls.Add(pnlRegisterCard, 1, 1);
            tblRoot.Dock = DockStyle.Fill;
            tblRoot.Location = new Point(0, 0);
            tblRoot.Margin = new Padding(0);
            tblRoot.Name = "tblRoot";
            tblRoot.RowCount = 3;
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.RowStyles.Add(new RowStyle());
            tblRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblRoot.Size = new Size(980, 800);
            tblRoot.TabIndex = 0;
            //
            // pnlRegisterCard
            //
            pnlRegisterCard.Anchor = AnchorStyles.None;
            pnlRegisterCard.BackColor = Color.White;
            pnlRegisterCard.BorderColor = Color.FromArgb(228, 221, 211);
            pnlRegisterCard.Controls.Add(tblRegisterCard);
            pnlRegisterCard.CornerRadius = 16;
            pnlRegisterCard.Location = new Point(260, 30);
            pnlRegisterCard.Margin = new Padding(0, 12, 0, 12);
            pnlRegisterCard.Name = "pnlRegisterCard";
            pnlRegisterCard.Padding = new Padding(28, 26, 28, 28);
            pnlRegisterCard.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlRegisterCard.Size = new Size(460, 740);
            pnlRegisterCard.TabIndex = 0;
            //
            // tblRegisterCard
            //
            tblRegisterCard.BackColor = Color.White;
            tblRegisterCard.ColumnCount = 1;
            tblRegisterCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRegisterCard.Controls.Add(tblRegisterHeader, 0, 0);
            tblRegisterCard.Controls.Add(pnlRegisterDivider, 0, 1);
            tblRegisterCard.Controls.Add(tblPhoneNumberGroup, 0, 2);
            tblRegisterCard.Controls.Add(tblPasswordGroup, 0, 3);
            tblRegisterCard.Controls.Add(tblConfirmPasswordGroup, 0, 4);
            tblRegisterCard.Controls.Add(tblNameGroup, 0, 5);
            tblRegisterCard.Controls.Add(tblEmailGroup, 0, 6);
            tblRegisterCard.Controls.Add(btnRegister, 0, 7);
            tblRegisterCard.Controls.Add(llbLogIn, 0, 8);
            tblRegisterCard.Dock = DockStyle.Fill;
            tblRegisterCard.Location = new Point(28, 26);
            tblRegisterCard.Margin = new Padding(0);
            tblRegisterCard.Name = "tblRegisterCard";
            tblRegisterCard.RowCount = 9;
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.RowStyles.Add(new RowStyle());
            tblRegisterCard.Size = new Size(404, 686);
            tblRegisterCard.TabIndex = 0;
            //
            // tblRegisterHeader
            //
            tblRegisterHeader.AutoSize = true;
            tblRegisterHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblRegisterHeader.BackColor = Color.White;
            tblRegisterHeader.ColumnCount = 2;
            tblRegisterHeader.ColumnStyles.Add(new ColumnStyle());
            tblRegisterHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRegisterHeader.Controls.Add(pnlRegisterAccentBar, 0, 0);
            tblRegisterHeader.Controls.Add(tblRegisterTitleStack, 1, 0);
            tblRegisterHeader.Dock = DockStyle.Fill;
            tblRegisterHeader.Location = new Point(0, 0);
            tblRegisterHeader.Margin = new Padding(0);
            tblRegisterHeader.Name = "tblRegisterHeader";
            tblRegisterHeader.RowCount = 1;
            tblRegisterHeader.RowStyles.Add(new RowStyle());
            tblRegisterHeader.Size = new Size(404, 52);
            tblRegisterHeader.TabIndex = 0;
            //
            // pnlRegisterAccentBar
            //
            pnlRegisterAccentBar.Anchor = AnchorStyles.Left;
            pnlRegisterAccentBar.BackColor = Color.FromArgb(44, 24, 16);
            pnlRegisterAccentBar.BorderColor = Color.FromArgb(220, 229, 225);
            pnlRegisterAccentBar.BorderThickness = 0F;
            pnlRegisterAccentBar.CardBackColor = Color.FromArgb(44, 24, 16);
            pnlRegisterAccentBar.CornerRadius = 3;
            pnlRegisterAccentBar.Location = new Point(0, 4);
            pnlRegisterAccentBar.Margin = new Padding(0, 0, 12, 0);
            pnlRegisterAccentBar.Name = "pnlRegisterAccentBar";
            pnlRegisterAccentBar.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            pnlRegisterAccentBar.Size = new Size(6, 44);
            pnlRegisterAccentBar.TabIndex = 0;
            //
            // tblRegisterTitleStack
            //
            tblRegisterTitleStack.Anchor = AnchorStyles.Left;
            tblRegisterTitleStack.AutoSize = true;
            tblRegisterTitleStack.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblRegisterTitleStack.BackColor = Color.White;
            tblRegisterTitleStack.ColumnCount = 1;
            tblRegisterTitleStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblRegisterTitleStack.Controls.Add(lblTitle, 0, 0);
            tblRegisterTitleStack.Controls.Add(lblSubTitle, 0, 1);
            tblRegisterTitleStack.Location = new Point(18, 0);
            tblRegisterTitleStack.Margin = new Padding(0);
            tblRegisterTitleStack.Name = "tblRegisterTitleStack";
            tblRegisterTitleStack.RowCount = 2;
            tblRegisterTitleStack.RowStyles.Add(new RowStyle());
            tblRegisterTitleStack.RowStyles.Add(new RowStyle());
            tblRegisterTitleStack.Size = new Size(300, 52);
            tblRegisterTitleStack.TabIndex = 1;
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(38, 22, 16);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN";
            //
            // lblSubTitle
            //
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 8.5F);
            lblSubTitle.ForeColor = Color.FromArgb(125, 110, 101);
            lblSubTitle.Location = new Point(0, 32);
            lblSubTitle.Margin = new Padding(0, 2, 0, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(300, 20);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Điền thông tin bên dưới để tạo tài khoản mới";
            //
            // pnlRegisterDivider
            //
            pnlRegisterDivider.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            pnlRegisterDivider.BackColor = Color.FromArgb(234, 229, 221);
            pnlRegisterDivider.Location = new Point(0, 66);
            pnlRegisterDivider.Margin = new Padding(0, 14, 0, 16);
            pnlRegisterDivider.MaximumSize = new Size(0, 2);
            pnlRegisterDivider.MinimumSize = new Size(0, 2);
            pnlRegisterDivider.Name = "pnlRegisterDivider";
            pnlRegisterDivider.Size = new Size(404, 2);
            pnlRegisterDivider.TabIndex = 1;
            //
            // tblPhoneNumberGroup
            //
            tblPhoneNumberGroup.AutoSize = true;
            tblPhoneNumberGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblPhoneNumberGroup.BackColor = Color.White;
            tblPhoneNumberGroup.ColumnCount = 1;
            tblPhoneNumberGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPhoneNumberGroup.Controls.Add(lblPhoneNumber, 0, 0);
            tblPhoneNumberGroup.Controls.Add(txtPhoneNumber, 0, 1);
            tblPhoneNumberGroup.Controls.Add(lblPhoneNumberError, 0, 2);
            tblPhoneNumberGroup.Dock = DockStyle.Fill;
            tblPhoneNumberGroup.Location = new Point(0, 84);
            tblPhoneNumberGroup.Margin = new Padding(0, 0, 0, 6);
            tblPhoneNumberGroup.Name = "tblPhoneNumberGroup";
            tblPhoneNumberGroup.RowCount = 3;
            tblPhoneNumberGroup.RowStyles.Add(new RowStyle());
            tblPhoneNumberGroup.RowStyles.Add(new RowStyle());
            tblPhoneNumberGroup.RowStyles.Add(new RowStyle());
            tblPhoneNumberGroup.Size = new Size(404, 90);
            tblPhoneNumberGroup.TabIndex = 2;
            //
            // lblPhoneNumber
            //
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPhoneNumber.ForeColor = Color.FromArgb(92, 74, 64);
            lblPhoneNumber.Location = new Point(0, 0);
            lblPhoneNumber.Margin = new Padding(0, 0, 0, 6);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(118, 20);
            lblPhoneNumber.TabIndex = 0;
            lblPhoneNumber.Text = "SĐT Đăng Nhập:";
            //
            // txtPhoneNumber
            //
            txtPhoneNumber.BackColor = Color.FromArgb(250, 248, 245);
            txtPhoneNumber.BorderColor = Color.FromArgb(221, 213, 202);
            txtPhoneNumber.BorderThickness = 1.2F;
            txtPhoneNumber.CardBackColor = Color.FromArgb(250, 248, 245);
            txtPhoneNumber.CornerRadius = 10;
            txtPhoneNumber.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtPhoneNumber.Dock = DockStyle.Fill;
            txtPhoneNumber.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtPhoneNumber.Font = new Font("Segoe UI", 9.2F);
            txtPhoneNumber.Location = new Point(0, 26);
            txtPhoneNumber.Margin = new Padding(0);
            txtPhoneNumber.MinimumSize = new Size(5, 42);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Padding = new Padding(11, 8, 11, 8);
            txtPhoneNumber.PlaceholderText = "VD: 0901234567";
            txtPhoneNumber.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPhoneNumber.Size = new Size(404, 42);
            txtPhoneNumber.TabIndex = 1;
            //
            // lblPhoneNumberError
            //
            lblPhoneNumberError.AutoSize = true;
            lblPhoneNumberError.Font = new Font("Segoe UI", 8F);
            lblPhoneNumberError.ForeColor = Color.FromArgb(180, 60, 46);
            lblPhoneNumberError.Location = new Point(0, 72);
            lblPhoneNumberError.Margin = new Padding(0, 4, 0, 0);
            lblPhoneNumberError.MaximumSize = new Size(404, 0);
            lblPhoneNumberError.MinimumSize = new Size(0, 18);
            lblPhoneNumberError.Name = "lblPhoneNumberError";
            lblPhoneNumberError.Size = new Size(0, 18);
            lblPhoneNumberError.TabIndex = 2;
            //
            // tblPasswordGroup
            //
            tblPasswordGroup.AutoSize = true;
            tblPasswordGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblPasswordGroup.BackColor = Color.White;
            tblPasswordGroup.ColumnCount = 1;
            tblPasswordGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPasswordGroup.Controls.Add(lblPassword, 0, 0);
            tblPasswordGroup.Controls.Add(tblPasswordInputRow, 0, 1);
            tblPasswordGroup.Controls.Add(lblPasswordError, 0, 2);
            tblPasswordGroup.Dock = DockStyle.Fill;
            tblPasswordGroup.Location = new Point(0, 180);
            tblPasswordGroup.Margin = new Padding(0, 0, 0, 6);
            tblPasswordGroup.Name = "tblPasswordGroup";
            tblPasswordGroup.RowCount = 3;
            tblPasswordGroup.RowStyles.Add(new RowStyle());
            tblPasswordGroup.RowStyles.Add(new RowStyle());
            tblPasswordGroup.RowStyles.Add(new RowStyle());
            tblPasswordGroup.Size = new Size(404, 90);
            tblPasswordGroup.TabIndex = 3;
            //
            // lblPassword
            //
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(92, 74, 64);
            lblPassword.Location = new Point(0, 0);
            lblPassword.Margin = new Padding(0, 0, 0, 6);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(77, 20);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Mật Khẩu:";
            //
            // tblPasswordInputRow
            //
            tblPasswordInputRow.AutoSize = true;
            tblPasswordInputRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblPasswordInputRow.BackColor = Color.White;
            tblPasswordInputRow.ColumnCount = 2;
            tblPasswordInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPasswordInputRow.ColumnStyles.Add(new ColumnStyle());
            tblPasswordInputRow.Controls.Add(txtPassword, 0, 0);
            tblPasswordInputRow.Controls.Add(btnTogglePassword, 1, 0);
            tblPasswordInputRow.Dock = DockStyle.Fill;
            tblPasswordInputRow.Location = new Point(0, 26);
            tblPasswordInputRow.Margin = new Padding(0);
            tblPasswordInputRow.Name = "tblPasswordInputRow";
            tblPasswordInputRow.RowCount = 1;
            tblPasswordInputRow.RowStyles.Add(new RowStyle());
            tblPasswordInputRow.Size = new Size(404, 42);
            tblPasswordInputRow.TabIndex = 1;
            //
            // txtPassword
            //
            txtPassword.BackColor = Color.FromArgb(250, 248, 245);
            txtPassword.BorderColor = Color.FromArgb(221, 213, 202);
            txtPassword.BorderThickness = 1.2F;
            txtPassword.CardBackColor = Color.FromArgb(250, 248, 245);
            txtPassword.CornerRadius = 10;
            txtPassword.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtPassword.Font = new Font("Segoe UI", 9.2F);
            txtPassword.IsPassword = true;
            txtPassword.Location = new Point(0, 0);
            txtPassword.Margin = new Padding(0, 0, 8, 0);
            txtPassword.MinimumSize = new Size(5, 42);
            txtPassword.Name = "txtPassword";
            txtPassword.Padding = new Padding(11, 8, 11, 8);
            txtPassword.PlaceholderText = "Tối thiểu 8 ký tự";
            txtPassword.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtPassword.Size = new Size(332, 42);
            txtPassword.TabIndex = 0;
            //
            // btnTogglePassword
            //
            btnTogglePassword.Anchor = AnchorStyles.Right;
            btnTogglePassword.BorderColor = Color.Transparent;
            btnTogglePassword.Cursor = Cursors.Hand;
            btnTogglePassword.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnTogglePassword.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnTogglePassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnTogglePassword.ForeColor = Color.FromArgb(44, 24, 16);
            btnTogglePassword.GradientEndColor = Color.Empty;
            btnTogglePassword.HoverBackColor = Color.FromArgb(226, 217, 204);
            btnTogglePassword.HoverGradientEndColor = Color.Empty;
            btnTogglePassword.Location = new Point(340, 0);
            btnTogglePassword.Margin = new Padding(0);
            btnTogglePassword.Name = "btnTogglePassword";
            btnTogglePassword.NormalBackColor = Color.FromArgb(239, 234, 226);
            btnTogglePassword.PressedBackColor = Color.FromArgb(212, 200, 184);
            btnTogglePassword.Size = new Size(64, 42);
            btnTogglePassword.TabIndex = 1;
            btnTogglePassword.TabStop = false;
            btnTogglePassword.Text = "Hiện";
            btnTogglePassword.Click += btnTogglePassword_Click;
            //
            // lblPasswordError
            //
            lblPasswordError.AutoSize = true;
            lblPasswordError.Font = new Font("Segoe UI", 8F);
            lblPasswordError.ForeColor = Color.FromArgb(180, 60, 46);
            lblPasswordError.Location = new Point(0, 72);
            lblPasswordError.Margin = new Padding(0, 4, 0, 0);
            lblPasswordError.MaximumSize = new Size(404, 0);
            lblPasswordError.MinimumSize = new Size(0, 18);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.Size = new Size(0, 18);
            lblPasswordError.TabIndex = 2;
            //
            // tblConfirmPasswordGroup
            //
            tblConfirmPasswordGroup.AutoSize = true;
            tblConfirmPasswordGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblConfirmPasswordGroup.BackColor = Color.White;
            tblConfirmPasswordGroup.ColumnCount = 1;
            tblConfirmPasswordGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblConfirmPasswordGroup.Controls.Add(lblComfirmPassword, 0, 0);
            tblConfirmPasswordGroup.Controls.Add(tblConfirmPasswordInputRow, 0, 1);
            tblConfirmPasswordGroup.Controls.Add(lblConfirmPasswordError, 0, 2);
            tblConfirmPasswordGroup.Dock = DockStyle.Fill;
            tblConfirmPasswordGroup.Location = new Point(0, 276);
            tblConfirmPasswordGroup.Margin = new Padding(0, 0, 0, 6);
            tblConfirmPasswordGroup.Name = "tblConfirmPasswordGroup";
            tblConfirmPasswordGroup.RowCount = 3;
            tblConfirmPasswordGroup.RowStyles.Add(new RowStyle());
            tblConfirmPasswordGroup.RowStyles.Add(new RowStyle());
            tblConfirmPasswordGroup.RowStyles.Add(new RowStyle());
            tblConfirmPasswordGroup.Size = new Size(404, 90);
            tblConfirmPasswordGroup.TabIndex = 4;
            //
            // lblComfirmPassword
            //
            lblComfirmPassword.AutoSize = true;
            lblComfirmPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblComfirmPassword.ForeColor = Color.FromArgb(92, 74, 64);
            lblComfirmPassword.Location = new Point(0, 0);
            lblComfirmPassword.Margin = new Padding(0, 0, 0, 6);
            lblComfirmPassword.Name = "lblComfirmPassword";
            lblComfirmPassword.Size = new Size(150, 20);
            lblComfirmPassword.TabIndex = 0;
            lblComfirmPassword.Text = "Xác Nhận Mật Khẩu:";
            //
            // tblConfirmPasswordInputRow
            //
            tblConfirmPasswordInputRow.AutoSize = true;
            tblConfirmPasswordInputRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblConfirmPasswordInputRow.BackColor = Color.White;
            tblConfirmPasswordInputRow.ColumnCount = 2;
            tblConfirmPasswordInputRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblConfirmPasswordInputRow.ColumnStyles.Add(new ColumnStyle());
            tblConfirmPasswordInputRow.Controls.Add(txtConfirmPassword, 0, 0);
            tblConfirmPasswordInputRow.Controls.Add(btnToggleConfirmPassword, 1, 0);
            tblConfirmPasswordInputRow.Dock = DockStyle.Fill;
            tblConfirmPasswordInputRow.Location = new Point(0, 26);
            tblConfirmPasswordInputRow.Margin = new Padding(0);
            tblConfirmPasswordInputRow.Name = "tblConfirmPasswordInputRow";
            tblConfirmPasswordInputRow.RowCount = 1;
            tblConfirmPasswordInputRow.RowStyles.Add(new RowStyle());
            tblConfirmPasswordInputRow.Size = new Size(404, 42);
            tblConfirmPasswordInputRow.TabIndex = 1;
            //
            // txtConfirmPassword
            //
            txtConfirmPassword.BackColor = Color.FromArgb(250, 248, 245);
            txtConfirmPassword.BorderColor = Color.FromArgb(221, 213, 202);
            txtConfirmPassword.BorderThickness = 1.2F;
            txtConfirmPassword.CardBackColor = Color.FromArgb(250, 248, 245);
            txtConfirmPassword.CornerRadius = 10;
            txtConfirmPassword.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtConfirmPassword.Dock = DockStyle.Fill;
            txtConfirmPassword.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtConfirmPassword.Font = new Font("Segoe UI", 9.2F);
            txtConfirmPassword.IsPassword = true;
            txtConfirmPassword.Location = new Point(0, 0);
            txtConfirmPassword.Margin = new Padding(0, 0, 8, 0);
            txtConfirmPassword.MinimumSize = new Size(5, 42);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Padding = new Padding(11, 8, 11, 8);
            txtConfirmPassword.PlaceholderText = "Nhập lại mật khẩu";
            txtConfirmPassword.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtConfirmPassword.Size = new Size(332, 42);
            txtConfirmPassword.TabIndex = 0;
            //
            // btnToggleConfirmPassword
            //
            btnToggleConfirmPassword.Anchor = AnchorStyles.Right;
            btnToggleConfirmPassword.BorderColor = Color.Transparent;
            btnToggleConfirmPassword.Cursor = Cursors.Hand;
            btnToggleConfirmPassword.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnToggleConfirmPassword.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnToggleConfirmPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnToggleConfirmPassword.ForeColor = Color.FromArgb(44, 24, 16);
            btnToggleConfirmPassword.GradientEndColor = Color.Empty;
            btnToggleConfirmPassword.HoverBackColor = Color.FromArgb(226, 217, 204);
            btnToggleConfirmPassword.HoverGradientEndColor = Color.Empty;
            btnToggleConfirmPassword.Location = new Point(340, 0);
            btnToggleConfirmPassword.Margin = new Padding(0);
            btnToggleConfirmPassword.Name = "btnToggleConfirmPassword";
            btnToggleConfirmPassword.NormalBackColor = Color.FromArgb(239, 234, 226);
            btnToggleConfirmPassword.PressedBackColor = Color.FromArgb(212, 200, 184);
            btnToggleConfirmPassword.Size = new Size(64, 42);
            btnToggleConfirmPassword.TabIndex = 1;
            btnToggleConfirmPassword.TabStop = false;
            btnToggleConfirmPassword.Text = "Hiện";
            btnToggleConfirmPassword.Click += btnToggleConfirmPassword_Click;
            //
            // lblConfirmPasswordError
            //
            lblConfirmPasswordError.AutoSize = true;
            lblConfirmPasswordError.Font = new Font("Segoe UI", 8F);
            lblConfirmPasswordError.ForeColor = Color.FromArgb(180, 60, 46);
            lblConfirmPasswordError.Location = new Point(0, 72);
            lblConfirmPasswordError.Margin = new Padding(0, 4, 0, 0);
            lblConfirmPasswordError.MaximumSize = new Size(404, 0);
            lblConfirmPasswordError.MinimumSize = new Size(0, 18);
            lblConfirmPasswordError.Name = "lblConfirmPasswordError";
            lblConfirmPasswordError.Size = new Size(0, 18);
            lblConfirmPasswordError.TabIndex = 2;
            //
            // tblNameGroup
            //
            tblNameGroup.AutoSize = true;
            tblNameGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblNameGroup.BackColor = Color.White;
            tblNameGroup.ColumnCount = 1;
            tblNameGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblNameGroup.Controls.Add(lblName, 0, 0);
            tblNameGroup.Controls.Add(txtName, 0, 1);
            tblNameGroup.Controls.Add(lblNameError, 0, 2);
            tblNameGroup.Dock = DockStyle.Fill;
            tblNameGroup.Location = new Point(0, 372);
            tblNameGroup.Margin = new Padding(0, 0, 0, 6);
            tblNameGroup.Name = "tblNameGroup";
            tblNameGroup.RowCount = 3;
            tblNameGroup.RowStyles.Add(new RowStyle());
            tblNameGroup.RowStyles.Add(new RowStyle());
            tblNameGroup.RowStyles.Add(new RowStyle());
            tblNameGroup.Size = new Size(404, 90);
            tblNameGroup.TabIndex = 5;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(92, 74, 64);
            lblName.Location = new Point(0, 0);
            lblName.Margin = new Padding(0, 0, 0, 6);
            lblName.Name = "lblName";
            lblName.Size = new Size(85, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Họ Và Tên:";
            //
            // txtName
            //
            txtName.BackColor = Color.FromArgb(250, 248, 245);
            txtName.BorderColor = Color.FromArgb(221, 213, 202);
            txtName.BorderThickness = 1.2F;
            txtName.CardBackColor = Color.FromArgb(250, 248, 245);
            txtName.CornerRadius = 10;
            txtName.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtName.Dock = DockStyle.Fill;
            txtName.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtName.Font = new Font("Segoe UI", 9.2F);
            txtName.Location = new Point(0, 26);
            txtName.Margin = new Padding(0);
            txtName.MinimumSize = new Size(5, 42);
            txtName.Name = "txtName";
            txtName.Padding = new Padding(11, 8, 11, 8);
            txtName.PlaceholderText = "VD: Nguyễn Văn A";
            txtName.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtName.Size = new Size(404, 42);
            txtName.TabIndex = 1;
            //
            // lblNameError
            //
            lblNameError.AutoSize = true;
            lblNameError.Font = new Font("Segoe UI", 8F);
            lblNameError.ForeColor = Color.FromArgb(180, 60, 46);
            lblNameError.Location = new Point(0, 72);
            lblNameError.Margin = new Padding(0, 4, 0, 0);
            lblNameError.MaximumSize = new Size(404, 0);
            lblNameError.MinimumSize = new Size(0, 18);
            lblNameError.Name = "lblNameError";
            lblNameError.Size = new Size(0, 18);
            lblNameError.TabIndex = 2;
            //
            // tblEmailGroup
            //
            tblEmailGroup.AutoSize = true;
            tblEmailGroup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tblEmailGroup.BackColor = Color.White;
            tblEmailGroup.ColumnCount = 1;
            tblEmailGroup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblEmailGroup.Controls.Add(lblEmail, 0, 0);
            tblEmailGroup.Controls.Add(txtEmail, 0, 1);
            tblEmailGroup.Controls.Add(lblEmailError, 0, 2);
            tblEmailGroup.Dock = DockStyle.Fill;
            tblEmailGroup.Location = new Point(0, 468);
            tblEmailGroup.Margin = new Padding(0, 0, 0, 6);
            tblEmailGroup.Name = "tblEmailGroup";
            tblEmailGroup.RowCount = 3;
            tblEmailGroup.RowStyles.Add(new RowStyle());
            tblEmailGroup.RowStyles.Add(new RowStyle());
            tblEmailGroup.RowStyles.Add(new RowStyle());
            tblEmailGroup.Size = new Size(404, 90);
            tblEmailGroup.TabIndex = 6;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(92, 74, 64);
            lblEmail.Location = new Point(0, 0);
            lblEmail.Margin = new Padding(0, 0, 0, 6);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(50, 20);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.BackColor = Color.FromArgb(250, 248, 245);
            txtEmail.BorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.BorderThickness = 1.2F;
            txtEmail.CardBackColor = Color.FromArgb(250, 248, 245);
            txtEmail.CornerRadius = 10;
            txtEmail.DefaultBorderColor = Color.FromArgb(221, 213, 202);
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.FocusBorderColor = Color.FromArgb(44, 24, 16);
            txtEmail.Font = new Font("Segoe UI", 9.2F);
            txtEmail.Location = new Point(0, 26);
            txtEmail.Margin = new Padding(0);
            txtEmail.MinimumSize = new Size(5, 42);
            txtEmail.Name = "txtEmail";
            txtEmail.Padding = new Padding(11, 8, 11, 8);
            txtEmail.PlaceholderText = "VD: ten@mien.com";
            txtEmail.ShadowColor = Color.FromArgb(18, 15, 46, 46);
            txtEmail.Size = new Size(404, 42);
            txtEmail.TabIndex = 1;
            //
            // lblEmailError
            //
            lblEmailError.AutoSize = true;
            lblEmailError.Font = new Font("Segoe UI", 8F);
            lblEmailError.ForeColor = Color.FromArgb(180, 60, 46);
            lblEmailError.Location = new Point(0, 72);
            lblEmailError.Margin = new Padding(0, 4, 0, 0);
            lblEmailError.MaximumSize = new Size(404, 0);
            lblEmailError.MinimumSize = new Size(0, 18);
            lblEmailError.Name = "lblEmailError";
            lblEmailError.Size = new Size(0, 18);
            lblEmailError.TabIndex = 2;
            //
            // btnRegister
            //
            btnRegister.BorderColor = Color.Transparent;
            btnRegister.CornerRadius = 21;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.DisabledBackColor = Color.FromArgb(221, 213, 202);
            btnRegister.DisabledForeColor = Color.FromArgb(130, 117, 107);
            btnRegister.Dock = DockStyle.Fill;
            btnRegister.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnRegister.ForeColor = Color.FromArgb(250, 246, 240);
            btnRegister.GradientEndColor = Color.FromArgb(68, 39, 27);
            btnRegister.HoverBackColor = Color.FromArgb(62, 35, 24);
            btnRegister.HoverGradientEndColor = Color.FromArgb(92, 54, 38);
            btnRegister.Location = new Point(0, 570);
            btnRegister.Margin = new Padding(0, 8, 0, 0);
            btnRegister.MinimumSize = new Size(160, 50);
            btnRegister.Name = "btnRegister";
            btnRegister.NormalBackColor = Color.FromArgb(44, 24, 16);
            btnRegister.PressedBackColor = Color.FromArgb(28, 15, 10);
            btnRegister.Size = new Size(404, 50);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "ĐĂNG KÝ  →";
            btnRegister.Click += btnRegister_Click;
            //
            // llbLogIn
            //
            llbLogIn.ActiveLinkColor = Color.FromArgb(44, 24, 16);
            llbLogIn.Anchor = AnchorStyles.None;
            llbLogIn.AutoSize = true;
            llbLogIn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            llbLogIn.LinkBehavior = LinkBehavior.HoverUnderline;
            llbLogIn.LinkColor = Color.FromArgb(140, 90, 60);
            llbLogIn.Location = new Point(110, 634);
            llbLogIn.Margin = new Padding(0, 14, 0, 0);
            llbLogIn.Name = "llbLogIn";
            llbLogIn.Size = new Size(184, 20);
            llbLogIn.TabIndex = 8;
            llbLogIn.TabStop = true;
            llbLogIn.Text = "Đã có tài khoản? Đăng nhập";
            llbLogIn.VisitedLinkColor = Color.FromArgb(140, 90, 60);
            llbLogIn.LinkClicked += llbLogIn_LinkClicked;
            //
            // RegisterForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(239, 236, 230);
            ClientSize = new Size(980, 800);
            Controls.Add(tblRoot);
            MinimumSize = new Size(540, 560);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký";
            tblRoot.ResumeLayout(false);
            pnlRegisterCard.ResumeLayout(false);
            tblRegisterCard.ResumeLayout(false);
            tblRegisterCard.PerformLayout();
            tblRegisterHeader.ResumeLayout(false);
            tblRegisterHeader.PerformLayout();
            tblRegisterTitleStack.ResumeLayout(false);
            tblRegisterTitleStack.PerformLayout();
            tblPhoneNumberGroup.ResumeLayout(false);
            tblPhoneNumberGroup.PerformLayout();
            tblPasswordGroup.ResumeLayout(false);
            tblPasswordGroup.PerformLayout();
            tblPasswordInputRow.ResumeLayout(false);
            tblConfirmPasswordGroup.ResumeLayout(false);
            tblConfirmPasswordGroup.PerformLayout();
            tblConfirmPasswordInputRow.ResumeLayout(false);
            tblNameGroup.ResumeLayout(false);
            tblNameGroup.PerformLayout();
            tblEmailGroup.ResumeLayout(false);
            tblEmailGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Controls.BufferedTableLayoutPanel tblRoot;
        private Controls.RoundedPanel pnlRegisterCard;
        private Controls.BufferedTableLayoutPanel tblRegisterCard;
        private Controls.BufferedTableLayoutPanel tblRegisterHeader;
        private Controls.RoundedPanel pnlRegisterAccentBar;
        private Controls.BufferedTableLayoutPanel tblRegisterTitleStack;
        private Label lblTitle;
        private Label lblSubTitle;
        private Panel pnlRegisterDivider;
        private Controls.BufferedTableLayoutPanel tblPhoneNumberGroup;
        private Label lblPhoneNumber;
        private Controls.ModernInputBox txtPhoneNumber;
        private Label lblPhoneNumberError;
        private Controls.BufferedTableLayoutPanel tblPasswordGroup;
        private Label lblPassword;
        private Controls.BufferedTableLayoutPanel tblPasswordInputRow;
        private Controls.ModernInputBox txtPassword;
        private Controls.RoundedButton btnTogglePassword;
        private Label lblPasswordError;
        private Controls.BufferedTableLayoutPanel tblConfirmPasswordGroup;
        private Label lblComfirmPassword;
        private Controls.BufferedTableLayoutPanel tblConfirmPasswordInputRow;
        private Controls.ModernInputBox txtConfirmPassword;
        private Controls.RoundedButton btnToggleConfirmPassword;
        private Label lblConfirmPasswordError;
        private Controls.BufferedTableLayoutPanel tblNameGroup;
        private Label lblName;
        private Controls.ModernInputBox txtName;
        private Label lblNameError;
        private Controls.BufferedTableLayoutPanel tblEmailGroup;
        private Label lblEmail;
        private Controls.ModernInputBox txtEmail;
        private Label lblEmailError;
        private Controls.RoundedButton btnRegister;
        private LinkLabel llbLogIn;
    }
}
